using WorkflowOrchestrator.Shared.Events;
using WorkflowOrchestrator.Shared.Models;

namespace WorkflowOrchestrator.BpmEngine.Services;

public class ReadModelProjection
{
    private readonly IWorkflowInstanceRepository _instanceRepository;
    private readonly ILogger<ReadModelProjection> _logger;

    public ReadModelProjection(
        IWorkflowInstanceRepository instanceRepository,
        ILogger<ReadModelProjection> logger)
    {
        _instanceRepository = instanceRepository;
        _logger = logger;
    }

    public async Task ApplyEventAsync(WorkflowEvent @event)
    {
        try
        {
            var instance = await _instanceRepository.GetByIdAsync(@event.WorkflowInstanceId);
            if (instance == null && @event is WorkflowInstanceCreatedEvent createdEvent)
            {
                // Create new instance from created event
                instance = new WorkflowInstance
                {
                    Id = @event.WorkflowInstanceId,
                    WorkflowDefinitionId = createdEvent.WorkflowDefinitionId,
                    Status = "Created",
                    CreatedAt = @event.Timestamp,
                    Variables = createdEvent.InitialVariables,
                    Tasks = new List<TaskInstance>()
                };
            }

            if (instance == null)
            {
                _logger.LogWarning("Instance {InstanceId} not found for event {EventType}", 
                    @event.WorkflowInstanceId, @event.EventType);
                return;
            }

            switch (@event)
            {
                case WorkflowInstanceStartedEvent started:
                    instance.Status = "Running";
                    instance.StartedAt = @event.Timestamp;
                    instance.StartedBy = started.StartedBy;
                    break;

                case WorkflowInstanceCompletedEvent completed:
                    instance.Status = "Completed";
                    instance.CompletedAt = @event.Timestamp;
                    instance.Variables = completed.FinalVariables;
                    break;

                case WorkflowInstanceFailedEvent failed:
                    instance.Status = "Failed";
                    break;

                case TaskCreatedEvent taskCreated:
                    var task = new TaskInstance
                    {
                        Id = taskCreated.TaskId,
                        WorkflowInstanceId = instance.Id,
                        NodeId = taskCreated.NodeId,
                        Status = "Pending",
                        CreatedAt = @event.Timestamp,
                        InputData = taskCreated.InputData
                    };
                    instance.Tasks.Add(task);
                    break;

                case TaskCompletedEvent taskCompleted:
                    var completedTask = instance.Tasks.FirstOrDefault(t => t.Id == taskCompleted.TaskId);
                    if (completedTask != null)
                    {
                        completedTask.Status = "Completed";
                        completedTask.CompletedAt = @event.Timestamp;
                        completedTask.OutputData = taskCompleted.OutputData;
                    }
                    break;

                case NodeTransitionEvent transition:
                    instance.CurrentNodeId = transition.ToNodeId;
                    break;
            }

            await _instanceRepository.SaveAsync(instance);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error applying event {EventType} to read model", @event.EventType);
        }
    }
}

