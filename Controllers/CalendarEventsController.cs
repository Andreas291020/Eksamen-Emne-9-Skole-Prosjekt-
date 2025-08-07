using Kalender2025.DTO;
using Kalender2025.Entities;
using Kalender2025.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Kalender2025.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CalendarEventsController : ControllerBase
{
    private readonly CalendarService _calendarService;
    private readonly ILogger<CalendarEventsController> _logger;

    public CalendarEventsController(CalendarService calendarService, ILogger<CalendarEventsController> logger)
    {
        _calendarService = calendarService;
        _logger = logger;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CalendarEventDto>>> GetEventsAsync()
    {
        var userId = GetUserId();
        _logger.LogInformation("Henter alle kalenderhendelser for bruker {UserId}", userId);

        var events = await _calendarService.GetAllEventsAsync(userId);
        return Ok(events.Select(e => e.ToDto()));
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<CalendarEventDto>>> GetEventsForUser(string userId)
    {
        _logger.LogInformation("Henter kalenderhendelser for spesifisert bruker {UserId}", userId);

        var events = await _calendarService.GetAllEventsAsync(userId);
        return Ok(events.Select(e => e.ToDto()));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CalendarEventDto>> GetEventAsync(int id)
    {
        var userId = GetUserId();
        _logger.LogInformation("Henter hendelse med ID {EventId} for bruker {UserId}", id, userId);

        var calendarEvent = await _calendarService.GetEventByIdAsync(id, userId);
        if (calendarEvent == null)
        {
            _logger.LogWarning("Fant ikke hendelse med ID {EventId} for bruker {UserId}", id, userId);
            return NotFound();
        }

        return Ok(calendarEvent.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<CalendarEventDto>> CreateEventAsync(CalendarEventDto dto)
    {
        var userId = GetUserId();
        dto.UserId = userId;
        _logger.LogInformation("Oppretter ny hendelse: {Title} for bruker {UserId}", dto.Title, userId);

        var baseDate = dto.Date.Date;
        var start = DateTime.Parse(dto.StartTime);
        var end = DateTime.Parse(dto.EndTime);

        var totalWeeks = Math.Min((dto.RecurrenceDurationInMonths ?? 1) * 4, 52);
        var interval = Math.Max(dto.RecurrenceIntervalInWeeks ?? 1, 1);
        var groupId = Guid.NewGuid();
        var created = new List<CalendarEvent>();

        for (int i = 0; i < (dto.IsRecurring ? totalWeeks : 1); i += interval)
        {
            var date = baseDate.AddDays(i * 7);
            var ev = new CalendarEvent
            {
                Title = dto.Title,
                Date = date,
                StartTime = new DateTime(date.Year, date.Month, date.Day, start.Hour, start.Minute, 0),
                EndTime = new DateTime(date.Year, date.Month, date.Day, end.Hour, end.Minute, 0),
                Description = dto.Description,
                Location = dto.Location,
                IsRecurring = dto.IsRecurring,
                RecurrenceIntervalInWeeks = interval,
                RecurrenceDurationInMonths = dto.RecurrenceDurationInMonths,
                UserId = userId
            };

            await _calendarService.AddEventAsync(ev, userId);
            await _calendarService.AddGroupEntryAsync(groupId, ev.Id);
            created.Add(ev);
        }

        _logger.LogInformation("Opprettet {Count} hendelse(r) med GroupId {GroupId} for bruker {UserId}", created.Count, groupId, userId);

        var first = created.First();
        return CreatedAtAction(nameof(GetEventAsync), new { id = first.Id }, first.ToDto());
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEventAsync(int id, CalendarEventDto dto)
    {
        if (id != dto.Id)
        {
            _logger.LogWarning("Mismatch i ID ved oppdatering: route {RouteId} vs dto {DtoId}", id, dto.Id);
            return BadRequest();
        }

        var userId = GetUserId();
        dto.UserId = userId;
        _logger.LogInformation("Oppdaterer hendelse med ID {EventId} for bruker {UserId}", id, userId);

        var existing = await _calendarService.GetEventByIdAsync(id, userId);
        if (existing == null)
        {
            _logger.LogWarning("Kan ikke oppdatere: Fant ikke hendelse med ID {EventId} for bruker {UserId}", id, userId);
            return NotFound();
        }

        var updated = dto.ToEntity();
        await _calendarService.UpdateEventAsync(updated, userId);

        _logger.LogInformation("Hendelse med ID {EventId} oppdatert for bruker {UserId}", id, userId);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEventAsync(int id)
    {
        var userId = GetUserId();

        var existing = await _calendarService.GetEventByIdAsync(id, userId);
        if (existing == null)
        {
            _logger.LogWarning("Forsøk på å slette hendelse {EventId} som ikke finnes for bruker {UserId}", id, userId);
            return NotFound();
        }

        var groupId = await _calendarService.GetGroupIdForEventAsync(id);

        if (groupId != null)
        {
            _logger.LogInformation("Sletter alle hendelser i gruppe {GroupId} for bruker {UserId}", groupId, userId);
            await _calendarService.DeleteEventsByGroupIdAsync(groupId.Value, userId);
        }
        else
        {
            _logger.LogInformation("Sletter enkelthendelse {EventId} for bruker {UserId}", id, userId);
            await _calendarService.DeleteEventAsync(id, userId);
        }

        return NoContent();
    }
}
