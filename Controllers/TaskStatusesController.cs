using Kalender2025.Data;
using Kalender2025.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kalender2025.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskStatusesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TaskStatusesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Henter alle statuser (Feks. Planned, In Progress, Completed)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskStatusEntry>>> GetStatuses()
    {
        return await _context.TaskStatuses.ToListAsync();
    }
    
    // Legger til en ny status i databasen
    [HttpPost]
    public async Task<ActionResult<TaskStatusEntry>> AddStatus(TaskStatusEntry status)
    {
        _context.TaskStatuses.Add(status);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStatuses), new { id = status.Id }, status);
    }
}