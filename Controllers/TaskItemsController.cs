using Kalender2025.DTO;
using Kalender2025.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kalender2025.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TaskItemsController : ControllerBase
{
    private readonly TaskService _taskService;
    private readonly ILogger<TaskItemsController> _logger;

    public TaskItemsController(TaskService taskService, ILogger<TaskItemsController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    // Henter alle oppgaver for den innloggede brukeren
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItemDTO>>> GetTasks()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogWarning("❌ Unauthorized access to GET tasks. No UserId found.");
            return Unauthorized();
        }

        var tasks = await _taskService.GetAllTasksForUserAsync(userId);
        return tasks.Select(t => t.ToDto()).ToList();
    }

    // Henter en spesifikk oppgave basert på ID
    [HttpGet("{id}")]
    public async Task<ActionResult<TaskItemDTO>> GetTask(int id)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var task = await _taskService.GetTaskByIdAsync(id, userId);
        if (task == null)
        {
            _logger.LogWarning("🔍 Task with Id {TaskId} not found.", id);
            return NotFound();
        }

        return task.ToDto();
    }

    // Oppretter en ny oppgave og knytter den til innlogget bruker
    [HttpPost]
    public async Task<ActionResult<TaskItemDTO>> CreateTask(TaskItemDTO dto)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var task = dto.ToEntity(userId);
        await _taskService.AddTaskAsync(task, userId);

        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task.ToDto());
    }

    // Oppdaterer en eksisterende oppgave
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, TaskItemDTO dto)
    {
        if (id != dto.Id)
        {
            _logger.LogWarning("⚠️ Update failed. TaskId mismatch: URL {UrlId} vs Body {BodyId}", id, dto.Id);
            return BadRequest();
        }

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var updatedEntity = dto.ToEntity(userId);
        await _taskService.UpdateTaskAsync(updatedEntity, userId);

        return NoContent();
    }

    // Sletter en oppgave basert på ID
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var task = await _taskService.GetTaskByIdAsync(id, userId);
        if (task == null)
        {
            _logger.LogWarning("❌ Delete failed. TaskId {TaskId} not found.", id);
            return NotFound();
        }

        await _taskService.DeleteTaskAsync(id, userId);
        return NoContent();
    }
}