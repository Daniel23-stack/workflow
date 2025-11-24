using System.Collections.Concurrent;
using WorkflowOrchestrator.Shared.Models;

namespace WorkflowOrchestrator.BpmEngine.Services;

public class WorkflowDefinitionRepository : IWorkflowDefinitionRepository
{
    private readonly ConcurrentDictionary<string, WorkflowDefinition> _definitions = new();
    private readonly ILogger<WorkflowDefinitionRepository> _logger;

    public WorkflowDefinitionRepository(ILogger<WorkflowDefinitionRepository> logger)
    {
        _logger = logger;
    }

    public Task<WorkflowDefinition?> GetByIdAsync(string id)
    {
        _definitions.TryGetValue(id, out var definition);
        return Task.FromResult(definition);
    }

    public Task<List<WorkflowDefinition>> GetAllAsync()
    {
        return Task.FromResult(_definitions.Values.ToList());
    }

    public Task<WorkflowDefinition> SaveAsync(WorkflowDefinition definition)
    {
        if (string.IsNullOrEmpty(definition.Id))
        {
            definition.Id = Guid.NewGuid().ToString();
        }

        definition.UpdatedAt = DateTime.UtcNow;
        if (definition.CreatedAt == default)
        {
            definition.CreatedAt = DateTime.UtcNow;
        }

        _definitions.AddOrUpdate(definition.Id, definition, (key, oldValue) => definition);
        _logger.LogInformation("Saved workflow definition {DefinitionId}", definition.Id);
        return Task.FromResult(definition);
    }

    public Task DeleteAsync(string id)
    {
        _definitions.TryRemove(id, out _);
        _logger.LogInformation("Deleted workflow definition {DefinitionId}", id);
        return Task.CompletedTask;
    }
}

