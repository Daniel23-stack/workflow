namespace WorkflowOrchestrator.Shared.Events;

public abstract class WorkflowEvent
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string WorkflowInstanceId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string EventType { get; set; } = string.Empty;
}

public class WorkflowInstanceCreatedEvent : WorkflowEvent
{
    public string WorkflowDefinitionId { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public Dictionary<string, object> InitialVariables { get; set; } = new();
}

public class WorkflowInstanceStartedEvent : WorkflowEvent
{
    public string StartedBy { get; set; } = string.Empty;
}

public class WorkflowInstanceCompletedEvent : WorkflowEvent
{
    public Dictionary<string, object> FinalVariables { get; set; } = new();
}

public class WorkflowInstanceFailedEvent : WorkflowEvent
{
    public string ErrorMessage { get; set; } = string.Empty;
    public string? FailedNodeId { get; set; }
}

public class TaskCreatedEvent : WorkflowEvent
{
    public string TaskId { get; set; } = string.Empty;
    public string NodeId { get; set; } = string.Empty;
    public Dictionary<string, object> InputData { get; set; } = new();
}

public class TaskStartedEvent : WorkflowEvent
{
    public string TaskId { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
}

public class TaskCompletedEvent : WorkflowEvent
{
    public string TaskId { get; set; } = string.Empty;
    public Dictionary<string, object> OutputData { get; set; } = new();
}

public class TaskFailedEvent : WorkflowEvent
{
    public string TaskId { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
}

public class NodeTransitionEvent : WorkflowEvent
{
    public string FromNodeId { get; set; } = string.Empty;
    public string ToNodeId { get; set; } = string.Empty;
    public string? EdgeId { get; set; }
}

