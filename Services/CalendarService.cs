using Kalender2025.Entities;
using Kalender2025.Interfaces;

namespace Kalender2025.Services
{
    public class CalendarService
    {
        private readonly ICalendarRepository _calendarRepository;

        public CalendarService(ICalendarRepository calendarRepository)
        {
            _calendarRepository = calendarRepository;
        }

        public Task<IEnumerable<CalendarEvent>> GetAllEventsAsync(string userId)
        {
            return _calendarRepository.GetAllEventsAsync(userId);
        }

        public Task<CalendarEvent?> GetEventByIdAsync(int id, string userId)
        {
            return _calendarRepository.GetEventByIdAsync(id, userId);
        }

        public Task AddEventAsync(CalendarEvent calendarEvent, string userId)
        {
            return _calendarRepository.AddEventAsync(calendarEvent, userId);
        }

        public Task UpdateEventAsync(CalendarEvent calendarEvent, string userId)
        {
            return _calendarRepository.UpdateEventAsync(calendarEvent, userId);
        }

        public Task DeleteEventAsync(int id, string userId)
        {
            return _calendarRepository.DeleteEventAsync(id, userId);
        }

        public Task AddGroupEntryAsync(Guid groupId, int eventId)
        {
            return _calendarRepository.AddGroupEntryAsync(groupId, eventId);
        }

        public Task<Guid?> GetGroupIdForEventAsync(int eventId)
        {
            return _calendarRepository.GetGroupIdForEventAsync(eventId);
        }

        public Task DeleteEventsByGroupIdAsync(Guid groupId, string userId)
        {
            return _calendarRepository.DeleteEventsByGroupIdAsync(groupId, userId);
        }
    }
} 