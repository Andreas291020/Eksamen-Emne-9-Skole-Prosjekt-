using Kalender2025.Entities;

namespace Kalender2025.DTO;

public static class CalendarEventExtensions
{
    public static CalendarEventDto ToDto(this CalendarEvent ev) => new()
    {
        Id = ev.Id,
        Title = ev.Title,
        Date = ev.Date,
        StartTime = ev.StartTime.ToString("O"),
        EndTime = ev.EndTime.ToString("O"),
        IsRecurring = ev.IsRecurring,
        RecurrenceIntervalInWeeks = ev.RecurrenceIntervalInWeeks,
        RecurrenceDurationInMonths = ev.RecurrenceDurationInMonths,
        Description = ev.Description,
        Location = ev.Location,
        UserId = ev.UserId
    };

    public static CalendarEvent ToEntity(this CalendarEventDto dto) => new()
    {
        Id = dto.Id,
        Title = dto.Title,
        Date = dto.Date,
        StartTime = DateTime.Parse(dto.StartTime),
        EndTime = DateTime.Parse(dto.EndTime),
        IsRecurring = dto.IsRecurring,
        RecurrenceIntervalInWeeks = dto.RecurrenceIntervalInWeeks,
        RecurrenceDurationInMonths = dto.RecurrenceDurationInMonths,
        Description = dto.Description,
        Location = dto.Location,
        UserId = dto.UserId
    };
}