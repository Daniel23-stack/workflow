using WorkflowOrchestrator.Shared.Events;

namespace WorkflowOrchestrator.BpmEngine.Services;

public interface IEventStoreService
{
    Task AppendEventAsync(string streamId, WorkflowEvent @event);
    Task<List<WorkflowEvent>> GetEventsAsync(string streamId);
    Task<List<WorkflowEvent>> GetEventsByTypeAsync(string eventType, int limit = 100);
}

