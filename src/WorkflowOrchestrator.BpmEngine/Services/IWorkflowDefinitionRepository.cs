using WorkflowOrchestrator.Shared.Models;

namespace WorkflowOrchestrator.BpmEngine.Services;

public interface IWorkflowDefinitionRepository
{
    Task<WorkflowDefinition?> GetByIdAsync(string id);
    Task<List<WorkflowDefinition>> GetAllAsync();
    Task<WorkflowDefinition> SaveAsync(WorkflowDefinition definition);
    Task DeleteAsync(string id);
}

