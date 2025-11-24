namespace WorkflowOrchestrator.Shared.Models;

public class WorkflowInstance
{
    public string Id { get; set; } = string.Empty;
    public string WorkflowDefinitionId { get; set; } = string.Empty;
    public string Status { get; set; } = "Created"; // Created, Running, Completed, Failed, Suspended
    public DateTime CreatedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? StartedBy { get; set; }
    public Dictionary<string, object> Variables { get; set; } = new();
    public string? CurrentNodeId { get; set; }
    public List<TaskInstance> Tasks { get; set; } = new();
}

public class TaskInstance
{
    public string Id { get; set; } = string.Empty;
    public string WorkflowInstanceId { get; set; } = string.Empty;
    public string NodeId { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending, InProgress, Completed, Failed
    public DateTime CreatedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? AssignedTo { get; set; }
    public Dictionary<string, object> InputData { get; set; } = new();
    public Dictionary<string, object> OutputData { get; set; } = new();
    public string? ErrorMessage { get; set; }
}

