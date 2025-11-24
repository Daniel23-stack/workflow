using WorkflowOrchestrator.Shared.DTOs;

namespace WorkflowOrchestrator.BpmEngine.Services;

public interface IRuleEngineClient
{
    Task<ExecuteRuleResponse> ExecuteRuleAsync(ExecuteRuleRequest request);
}

