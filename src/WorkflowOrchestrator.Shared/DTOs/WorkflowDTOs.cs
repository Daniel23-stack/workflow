namespace WorkflowOrchestrator.Shared.DTOs;

public class CreateWorkflowDefinitionRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<WorkflowNodeDTO> Nodes { get; set; } = new();
    public List<WorkflowEdgeDTO> Edges { get; set; } = new();
}

public class CreateWorkflowInstanceRequest
{
    public string WorkflowDefinitionId { get; set; } = string.Empty;
    public Dictionary<string, object> Variables { get; set; } = new();
}

public class WorkflowNodeDTO
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public Dictionary<string, object> Properties { get; set; } = new();
    public PositionDTO Position { get; set; } = new();
}

public class WorkflowEdgeDTO
{
    public string Id { get; set; } = string.Empty;
    public string SourceId { get; set; } = string.Empty;
    public string TargetId { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? Condition { get; set; }
}

public class PositionDTO
{
    public double X { get; set; }
    public double Y { get; set; }
}

public class ExecuteRuleRequest
{
    public string RuleId { get; set; } = string.Empty;
    public Dictionary<string, object> Context { get; set; } = new();
    public Dictionary<string, object> Variables { get; set; } = new();
}

public class ExecuteRuleResponse
{
    public bool Success { get; set; }
    public object? Result { get; set; }
    public string? ErrorMessage { get; set; }
    public Dictionary<string, object> OutputVariables { get; set; } = new();
}

