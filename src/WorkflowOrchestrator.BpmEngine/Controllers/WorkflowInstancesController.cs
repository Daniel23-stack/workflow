using Microsoft.AspNetCore.Mvc;
using WorkflowOrchestrator.BpmEngine.Services;
using WorkflowOrchestrator.Shared.DTOs;
using WorkflowOrchestrator.Shared.Models;

namespace WorkflowOrchestrator.BpmEngine.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkflowInstancesController : ControllerBase
{
    private readonly IWorkflowEngine _engine;
    private readonly ILogger<WorkflowInstancesController> _logger;

    public WorkflowInstancesController(
        IWorkflowEngine engine,
        ILogger<WorkflowInstancesController> logger)
    {
        _engine = engine;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<WorkflowInstance>>> GetAll([FromQuery] string? workflowDefinitionId)
    {
        var instances = await _engine.GetInstancesAsync(workflowDefinitionId);
        return Ok(instances);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkflowInstance>> GetById(string id)
    {
        var instance = await _engine.GetInstanceAsync(id);
        if (instance == null)
        {
            return NotFound();
        }
        return Ok(instance);
    }

    [HttpPost]
    public async Task<ActionResult<WorkflowInstance>> Create([FromBody] CreateWorkflowInstanceRequest request)
    {
        try
        {
            var userId = User.Identity?.Name ?? "system";
            var instance = await _engine.CreateInstanceAsync(request, userId);
            return CreatedAtAction(nameof(GetById), new { id = instance.Id }, instance);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating workflow instance");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/start")]
    public async Task<ActionResult<WorkflowInstance>> Start(string id)
    {
        try
        {
            var userId = User.Identity?.Name ?? "system";
            var instance = await _engine.StartInstanceAsync(id, userId);
            return Ok(instance);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting workflow instance {InstanceId}", id);
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/execute")]
    public async Task<ActionResult<WorkflowInstance>> ExecuteNextStep(string id)
    {
        try
        {
            var instance = await _engine.ExecuteNextStepAsync(id);
            return Ok(instance);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing next step for workflow instance {InstanceId}", id);
            return BadRequest(new { error = ex.Message });
        }
    }
}

