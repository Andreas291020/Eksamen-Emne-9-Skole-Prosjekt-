using Kalender2025.Data;
using Kalender2025.Entities;
using Kalender2025.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Kalender2025.Repositories
{
    public class CalendarEventRepository : ICalendarRepository
    {
        private readonly ApplicationDbContext _context;

        public CalendarEventRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CalendarEvent>> GetAllEventsAsync(string userId)
        {
            return await _context.CalendarEvents
                .Where(e => e.UserId == userId)
                .ToListAsync();
        }

        public async Task<CalendarEvent?> GetEventByIdAsync(int id, string userId)
        {
            return await _context.CalendarEvents
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        }

        public async Task AddEventAsync(CalendarEvent calendarEvent, string userId)
        {
            calendarEvent.UserId = userId;
            _context.CalendarEvents.Add(calendarEvent);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEventAsync(CalendarEvent calendarEvent, string userId)
        {
            var existing = await _context.CalendarEvents
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == calendarEvent.Id && e.UserId == userId);

            if (existing != null)
            {
                calendarEvent.UserId = userId; // sikkerhet
                _context.CalendarEvents.Update(calendarEvent);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteEventAsync(int id, string userId)
        {
            var calendarEvent = await _context.CalendarEvents
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

            if (calendarEvent != null)
            {
                _context.CalendarEvents.Remove(calendarEvent);
                await _context.SaveChangesAsync();
            }
        }
        
        public async Task AddGroupEntryAsync(Guid groupId, int eventId)
        {
            var entry = new EventGroup
            {
                GroupId = groupId,
                CalendarEventId = eventId
            };

            _context.EventGroups.Add(entry);
            await _context.SaveChangesAsync();
        }
        
        public async Task<Guid?> GetGroupIdForEventAsync(int eventId)
        {
            var entry = await _context.EventGroups
                .FirstOrDefaultAsync(g => g.CalendarEventId == eventId);

            return entry?.GroupId;
        }
        
        public async Task DeleteEventsByGroupIdAsync(Guid groupId, string userId)
        {
            var groupEntries = await _context.EventGroups
                .Where(g => g.GroupId == groupId)
                .ToListAsync();

            var eventIds = groupEntries.Select(g => g.CalendarEventId).ToList();

            var eventsToDelete = await _context.CalendarEvents
                .Where(e => eventIds.Contains(e.Id) && e.UserId == userId)
                .ToListAsync();

            _context.EventGroups.RemoveRange(groupEntries);
            _context.CalendarEvents.RemoveRange(eventsToDelete);

            await _context.SaveChangesAsync();
        }
    }
}
