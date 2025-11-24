using WorkflowOrchestrator.Shared.Models;

namespace WorkflowOrchestrator.BpmEngine.Services;

public interface IWorkflowInstanceRepository
{
    Task<WorkflowInstance?> GetByIdAsync(string id);
    Task<List<WorkflowInstance>> GetAllAsync(string? workflowDefinitionId = null);
    Task<WorkflowInstance> SaveAsync(WorkflowInstance instance);
    Task DeleteAsync(string id);
}

