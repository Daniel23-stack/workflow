using System.Collections.Concurrent;
using WorkflowOrchestrator.Shared.Events;

namespace WorkflowOrchestrator.BpmEngine.Services;

public class InMemoryEventStoreService : IEventStoreService
{
    private readonly ConcurrentDictionary<string, List<WorkflowEvent>> _events = new();
    private readonly ILogger<InMemoryEventStoreService> _logger;

    public InMemoryEventStoreService(ILogger<InMemoryEventStoreService> logger)
    {
        _logger = logger;
    }

    public Task AppendEventAsync(string streamId, WorkflowEvent @event)
    {
        _events.AddOrUpdate(streamId, 
            new List<WorkflowEvent> { @event },
            (key, existing) => { existing.Add(@event); return existing; });
        
        _logger.LogDebug("Appended event {EventType} to stream {StreamId}", @event.EventType, streamId);
        return Task.CompletedTask;
    }

    public Task<List<WorkflowEvent>> GetEventsAsync(string streamId)
    {
        if (_events.TryGetValue(streamId, out var events))
        {
            return Task.FromResult(events);
        }
        return Task.FromResult(new List<WorkflowEvent>());
    }

    public Task<List<WorkflowEvent>> GetEventsByTypeAsync(string eventType, int limit = 100)
    {
        var allEvents = _events.Values
            .SelectMany(e => e)
            .Where(e => e.EventType == eventType)
            .Take(limit)
            .ToList();
        
        return Task.FromResult(allEvents);
    }
}

