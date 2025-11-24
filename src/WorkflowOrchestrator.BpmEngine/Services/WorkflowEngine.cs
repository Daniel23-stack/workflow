using WorkflowOrchestrator.Shared.DTOs;
using WorkflowOrchestrator.Shared.Events;
using WorkflowOrchestrator.Shared.Models;

namespace WorkflowOrchestrator.BpmEngine.Services;

public class WorkflowEngine : IWorkflowEngine
{
    private readonly IWorkflowDefinitionRepository _definitionRepository;
    private readonly IWorkflowInstanceRepository _instanceRepository;
    private readonly IEventStoreService _eventStore;
    private readonly IRuleEngineClient _ruleEngine;
    private readonly ILogger<WorkflowEngine> _logger;

    public WorkflowEngine(
        IWorkflowDefinitionRepository definitionRepository,
        IWorkflowInstanceRepository instanceRepository,
        IEventStoreService eventStore,
        IRuleEngineClient ruleEngine,
        ILogger<WorkflowEngine> logger)
    {
        _definitionRepository = definitionRepository;
        _instanceRepository = instanceRepository;
        _eventStore = eventStore;
        _ruleEngine = ruleEngine;
        _logger = logger;
    }

    public async Task<WorkflowInstance> CreateInstanceAsync(CreateWorkflowInstanceRequest request, string userId)
    {
        var definition = await _definitionRepository.GetByIdAsync(request.WorkflowDefinitionId);
        if (definition == null)
        {
            throw new InvalidOperationException($"Workflow definition {request.WorkflowDefinitionId} not found");
        }

        var instance = new WorkflowInstance
        {
            Id = Guid.NewGuid().ToString(),
            WorkflowDefinitionId = request.WorkflowDefinitionId,
            Status = "Created",
            CreatedAt = DateTime.UtcNow,
            Variables = request.Variables,
            Tasks = new List<TaskInstance>()
        };

        await _instanceRepository.SaveAsync(instance);

        var @event = new WorkflowInstanceCreatedEvent
        {
            WorkflowInstanceId = instance.Id,
            WorkflowDefinitionId = definition.Id,
            CreatedBy = userId,
            InitialVariables = request.Variables,
            EventType = nameof(WorkflowInstanceCreatedEvent)
        };

        await _eventStore.AppendEventAsync(instance.Id, @event);

        _logger.LogInformation("Created workflow instance {InstanceId} for definition {DefinitionId}", 
            instance.Id, definition.Id);

        return instance;
    }

    public async Task<WorkflowInstance> StartInstanceAsync(string instanceId, string userId)
    {
        var instance = await _instanceRepository.GetByIdAsync(instanceId);
        if (instance == null)
        {
            throw new InvalidOperationException($"Workflow instance {instanceId} not found");
        }

        if (instance.Status != "Created")
        {
            throw new InvalidOperationException($"Workflow instance {instanceId} is not in Created state");
        }

        var definition = await _definitionRepository.GetByIdAsync(instance.WorkflowDefinitionId);
        if (definition == null)
        {
            throw new InvalidOperationException($"Workflow definition {instance.WorkflowDefinitionId} not found");
        }

        instance.Status = "Running";
        instance.StartedAt = DateTime.UtcNow;
        instance.StartedBy = userId;

        // Find start node
        var startNode = definition.Nodes.FirstOrDefault(n => n.Type == "Start");
        if (startNode != null)
        {
            instance.CurrentNodeId = startNode.Id;
        }

        await _instanceRepository.SaveAsync(instance);

        var @event = new WorkflowInstanceStartedEvent
        {
            WorkflowInstanceId = instance.Id,
            StartedBy = userId,
            EventType = nameof(WorkflowInstanceStartedEvent)
        };

        await _eventStore.AppendEventAsync(instance.Id, @event);

        // Execute first step
        await ExecuteNextStepAsync(instanceId);

        return instance;
    }

    public async Task<WorkflowInstance> ExecuteNextStepAsync(string instanceId)
    {
        var instance = await _instanceRepository.GetByIdAsync(instanceId);
        if (instance == null)
        {
            throw new InvalidOperationException($"Workflow instance {instanceId} not found");
        }

        if (instance.Status != "Running")
        {
            return instance;
        }

        var definition = await _definitionRepository.GetByIdAsync(instance.WorkflowDefinitionId);
        if (definition == null)
        {
            throw new InvalidOperationException($"Workflow definition {instance.WorkflowDefinitionId} not found");
        }

        if (string.IsNullOrEmpty(instance.CurrentNodeId))
        {
            // Workflow completed
            instance.Status = "Completed";
            instance.CompletedAt = DateTime.UtcNow;
            await _instanceRepository.SaveAsync(instance);

            var @event = new WorkflowInstanceCompletedEvent
            {
                WorkflowInstanceId = instance.Id,
                FinalVariables = instance.Variables,
                EventType = nameof(WorkflowInstanceCompletedEvent)
            };
            await _eventStore.AppendEventAsync(instance.Id, @event);
            return instance;
        }

        var currentNode = definition.Nodes.FirstOrDefault(n => n.Id == instance.CurrentNodeId);
        if (currentNode == null)
        {
            throw new InvalidOperationException($"Node {instance.CurrentNodeId} not found in workflow definition");
        }

        try
        {
            switch (currentNode.Type)
            {
                case "Task":
                    await ExecuteTaskNodeAsync(instance, definition, currentNode);
                    break;
                case "Decision":
                    await ExecuteDecisionNodeAsync(instance, definition, currentNode);
                    break;
                case "Gateway":
                    await ExecuteGatewayNodeAsync(instance, definition, currentNode);
                    break;
                case "End":
                    instance.Status = "Completed";
                    instance.CompletedAt = DateTime.UtcNow;
                    instance.CurrentNodeId = null;
                    await _instanceRepository.SaveAsync(instance);

                    var completedEvent = new WorkflowInstanceCompletedEvent
                    {
                        WorkflowInstanceId = instance.Id,
                        FinalVariables = instance.Variables,
                        EventType = nameof(WorkflowInstanceCompletedEvent)
                    };
                    await _eventStore.AppendEventAsync(instance.Id, completedEvent);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing node {NodeId} in instance {InstanceId}", currentNode.Id, instanceId);
            instance.Status = "Failed";
            await _instanceRepository.SaveAsync(instance);

            var failedEvent = new WorkflowInstanceFailedEvent
            {
                WorkflowInstanceId = instance.Id,
                ErrorMessage = ex.Message,
                FailedNodeId = currentNode.Id,
                EventType = nameof(WorkflowInstanceFailedEvent)
            };
            await _eventStore.AppendEventAsync(instance.Id, failedEvent);
            throw;
        }

        return await _instanceRepository.GetByIdAsync(instanceId) ?? instance;
    }

    private async Task ExecuteTaskNodeAsync(WorkflowInstance instance, WorkflowDefinition definition, WorkflowNode node)
    {
        var task = new TaskInstance
        {
            Id = Guid.NewGuid().ToString(),
            WorkflowInstanceId = instance.Id,
            NodeId = node.Id,
            Status = "InProgress",
            CreatedAt = DateTime.UtcNow,
            StartedAt = DateTime.UtcNow,
            InputData = instance.Variables
        };

        instance.Tasks.Add(task);
        await _instanceRepository.SaveAsync(instance);

        var taskCreatedEvent = new TaskCreatedEvent
        {
            WorkflowInstanceId = instance.Id,
            TaskId = task.Id,
            NodeId = node.Id,
            InputData = task.InputData,
            EventType = nameof(TaskCreatedEvent)
        };
        await _eventStore.AppendEventAsync(instance.Id, taskCreatedEvent);

        // Check if task has a rule to execute
        if (node.Properties.TryGetValue("ruleId", out var ruleIdObj) && ruleIdObj is string ruleId)
        {
            var ruleRequest = new ExecuteRuleRequest
            {
                RuleId = ruleId,
                Context = new Dictionary<string, object> { { "nodeId", node.Id }, { "workflowInstanceId", instance.Id } },
                Variables = instance.Variables
            };

            var ruleResponse = await _ruleEngine.ExecuteRuleAsync(ruleRequest);
            if (ruleResponse.Success && ruleResponse.OutputVariables != null)
            {
                foreach (var kvp in ruleResponse.OutputVariables)
                {
                    instance.Variables[kvp.Key] = kvp.Value;
                }
            }
        }

        // Simulate task completion (in real scenario, this would wait for external completion)
        task.Status = "Completed";
        task.CompletedAt = DateTime.UtcNow;
        task.OutputData = instance.Variables;

        await _instanceRepository.SaveAsync(instance);

        var taskCompletedEvent = new TaskCompletedEvent
        {
            WorkflowInstanceId = instance.Id,
            TaskId = task.Id,
            OutputData = task.OutputData,
            EventType = nameof(TaskCompletedEvent)
        };
        await _eventStore.AppendEventAsync(instance.Id, taskCompletedEvent);

        // Move to next node
        await MoveToNextNodeAsync(instance, definition, node);
    }

    private async Task ExecuteDecisionNodeAsync(WorkflowInstance instance, WorkflowDefinition definition, WorkflowNode node)
    {
        // Get outgoing edges
        var outgoingEdges = definition.Edges.Where(e => e.SourceId == node.Id).ToList();

        if (outgoingEdges.Count == 0)
        {
            throw new InvalidOperationException($"Decision node {node.Id} has no outgoing edges");
        }

        // Evaluate conditions on edges
        WorkflowEdge? selectedEdge = null;
        foreach (var edge in outgoingEdges)
        {
            if (string.IsNullOrEmpty(edge.Condition))
            {
                // Default path
                selectedEdge = edge;
                break;
            }

            // Evaluate condition using rule engine
            var ruleRequest = new ExecuteRuleRequest
            {
                RuleId = "condition-evaluator",
                Context = new Dictionary<string, object> { { "condition", edge.Condition } },
                Variables = instance.Variables
            };

            var ruleResponse = await _ruleEngine.ExecuteRuleAsync(ruleRequest);
            if (ruleResponse.Success && ruleResponse.Result is bool result && result)
            {
                selectedEdge = edge;
                break;
            }
        }

        if (selectedEdge == null)
        {
            throw new InvalidOperationException($"No valid path found from decision node {node.Id}");
        }

        var transitionEvent = new NodeTransitionEvent
        {
            WorkflowInstanceId = instance.Id,
            FromNodeId = node.Id,
            ToNodeId = selectedEdge.TargetId,
            EdgeId = selectedEdge.Id,
            EventType = nameof(NodeTransitionEvent)
        };
        await _eventStore.AppendEventAsync(instance.Id, transitionEvent);

        instance.CurrentNodeId = selectedEdge.TargetId;
        await _instanceRepository.SaveAsync(instance);
    }

    private async Task ExecuteGatewayNodeAsync(WorkflowInstance instance, WorkflowDefinition definition, WorkflowNode node)
    {
        // Gateway nodes typically just pass through - move to next node
        await MoveToNextNodeAsync(instance, definition, node);
    }

    private async Task MoveToNextNodeAsync(WorkflowInstance instance, WorkflowDefinition definition, WorkflowNode currentNode)
    {
        var outgoingEdges = definition.Edges.Where(e => e.SourceId == currentNode.Id).ToList();
        if (outgoingEdges.Count > 0)
        {
            var nextEdge = outgoingEdges.First();
            instance.CurrentNodeId = nextEdge.TargetId;

            var transitionEvent = new NodeTransitionEvent
            {
                WorkflowInstanceId = instance.Id,
                FromNodeId = currentNode.Id,
                ToNodeId = nextEdge.TargetId,
                EdgeId = nextEdge.Id,
                EventType = nameof(NodeTransitionEvent)
            };
            await _eventStore.AppendEventAsync(instance.Id, transitionEvent);

            await _instanceRepository.SaveAsync(instance);
        }
        else
        {
            // No outgoing edges - workflow ends
            instance.CurrentNodeId = null;
            await _instanceRepository.SaveAsync(instance);
        }
    }

    public async Task<WorkflowInstance?> GetInstanceAsync(string instanceId)
    {
        return await _instanceRepository.GetByIdAsync(instanceId);
    }

    public async Task<List<WorkflowInstance>> GetInstancesAsync(string? workflowDefinitionId = null)
    {
        return await _instanceRepository.GetAllAsync(workflowDefinitionId);
    }
}

