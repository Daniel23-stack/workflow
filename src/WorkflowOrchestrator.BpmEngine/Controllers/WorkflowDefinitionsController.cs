using Microsoft.AspNetCore.Mvc;
using WorkflowOrchestrator.BpmEngine.Services;
using WorkflowOrchestrator.Shared.DTOs;
using WorkflowOrchestrator.Shared.Models;

namespace WorkflowOrchestrator.BpmEngine.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkflowDefinitionsController : ControllerBase
{
    private readonly IWorkflowDefinitionRepository _repository;
    private readonly ILogger<WorkflowDefinitionsController> _logger;

    public WorkflowDefinitionsController(
        IWorkflowDefinitionRepository repository,
        ILogger<WorkflowDefinitionsController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<WorkflowDefinition>>> GetAll()
    {
        var definitions = await _repository.GetAllAsync();
        return Ok(definitions);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkflowDefinition>> GetById(string id)
    {
        var definition = await _repository.GetByIdAsync(id);
        if (definition == null)
        {
            return NotFound();
        }
        return Ok(definition);
    }

    [HttpPost]
    public async Task<ActionResult<WorkflowDefinition>> Create([FromBody] CreateWorkflowDefinitionRequest request)
    {
        var definition = new WorkflowDefinition
        {
            Name = request.Name,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = User.Identity?.Name ?? "system",
            Nodes = request.Nodes.Select(n => new WorkflowNode
            {
                Id = n.Id,
                Type = n.Type,
                Label = n.Label,
                Properties = n.Properties,
                Position = new Position { X = n.Position.X, Y = n.Position.Y }
            }).ToList(),
            Edges = request.Edges.Select(e => new WorkflowEdge
            {
                Id = e.Id,
                SourceId = e.SourceId,
                TargetId = e.TargetId,
                Label = e.Label,
                Condition = e.Condition
            }).ToList()
        };

        var saved = await _repository.SaveAsync(definition);
        return CreatedAtAction(nameof(GetById), new { id = saved.Id }, saved);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<WorkflowDefinition>> Update(string id, [FromBody] CreateWorkflowDefinitionRequest request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Name = request.Name;
        existing.Description = request.Description;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.Nodes = request.Nodes.Select(n => new WorkflowNode
        {
            Id = n.Id,
            Type = n.Type,
            Label = n.Label,
            Properties = n.Properties,
            Position = new Position { X = n.Position.X, Y = n.Position.Y }
        }).ToList();
        existing.Edges = request.Edges.Select(e => new WorkflowEdge
        {
            Id = e.Id,
            SourceId = e.SourceId,
            TargetId = e.TargetId,
            Label = e.Label,
            Condition = e.Condition
        }).ToList();

        var updated = await _repository.SaveAsync(existing);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        await _repository.DeleteAsync(id);
        return NoContent();
    }
}

