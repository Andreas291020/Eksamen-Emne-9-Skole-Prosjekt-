using Kalender2025.Entities;

namespace Kalender2025.Interfaces
{
    public interface ICalendarRepository
    {
        Task<IEnumerable<CalendarEvent>> GetAllEventsAsync(string userId);
        Task<CalendarEvent?> GetEventByIdAsync(int id, string userId);
        Task AddEventAsync(CalendarEvent calendarEvent, string userId);
        Task UpdateEventAsync(CalendarEvent calendarEvent, string userId);
        Task DeleteEventAsync(int id, string userId);
        Task AddGroupEntryAsync(Guid groupId, int eventId);
        Task<Guid?> GetGroupIdForEventAsync(int eventId);
        Task DeleteEventsByGroupIdAsync(Guid groupId, string userId);
    }
}