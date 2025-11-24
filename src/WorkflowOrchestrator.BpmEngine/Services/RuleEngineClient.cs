using System.Net.Http.Json;
using System.Text.Json;
using WorkflowOrchestrator.Shared.DTOs;

namespace WorkflowOrchestrator.BpmEngine.Services;

public class RuleEngineClient : IRuleEngineClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RuleEngineClient> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public RuleEngineClient(HttpClient httpClient, ILogger<RuleEngineClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ExecuteRuleResponse> ExecuteRuleAsync(ExecuteRuleRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/rules/execute", request, JsonOptions);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ExecuteRuleResponse>(JsonOptions);
            return result ?? new ExecuteRuleResponse { Success = false, ErrorMessage = "Invalid response from rule engine" };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling rule engine");
            return new ExecuteRuleResponse
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }
}

