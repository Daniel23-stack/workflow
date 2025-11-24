using WorkflowOrchestrator.Shared.DTOs;
using WorkflowOrchestrator.Shared.Models;

namespace WorkflowOrchestrator.BpmEngine.Services;

public interface IWorkflowEngine
{
    Task<WorkflowInstance> CreateInstanceAsync(CreateWorkflowInstanceRequest request, string userId);
    Task<WorkflowInstance> StartInstanceAsync(string instanceId, string userId);
    Task<WorkflowInstance> ExecuteNextStepAsync(string instanceId);
    Task<WorkflowInstance?> GetInstanceAsync(string instanceId);
    Task<List<WorkflowInstance>> GetInstancesAsync(string? workflowDefinitionId = null);
}

