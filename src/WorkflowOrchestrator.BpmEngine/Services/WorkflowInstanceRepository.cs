using System.Collections.Concurrent;
using WorkflowOrchestrator.Shared.Models;

namespace WorkflowOrchestrator.BpmEngine.Services;

public class WorkflowInstanceRepository : IWorkflowInstanceRepository
{
    private readonly ConcurrentDictionary<string, WorkflowInstance> _instances = new();
    private readonly ILogger<WorkflowInstanceRepository> _logger;

    public WorkflowInstanceRepository(ILogger<WorkflowInstanceRepository> logger)
    {
        _logger = logger;
    }

    public Task<WorkflowInstance?> GetByIdAsync(string id)
    {
        _instances.TryGetValue(id, out var instance);
        return Task.FromResult(instance);
    }

    public Task<List<WorkflowInstance>> GetAllAsync(string? workflowDefinitionId = null)
    {
        var instances = _instances.Values.AsEnumerable();
        if (!string.IsNullOrEmpty(workflowDefinitionId))
        {
            instances = instances.Where(i => i.WorkflowDefinitionId == workflowDefinitionId);
        }
        return Task.FromResult(instances.ToList());
    }

    public Task<WorkflowInstance> SaveAsync(WorkflowInstance instance)
    {
        _instances.AddOrUpdate(instance.Id, instance, (key, oldValue) => instance);
        _logger.LogDebug("Saved workflow instance {InstanceId}", instance.Id);
        return Task.FromResult(instance);
    }

    public Task DeleteAsync(string id)
    {
        _instances.TryRemove(id, out _);
        _logger.LogInformation("Deleted workflow instance {InstanceId}", id);
        return Task.CompletedTask;
    }
}

