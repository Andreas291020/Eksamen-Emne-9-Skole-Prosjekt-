using Kalender2025.Controllers;
using Kalender2025.Data;
using Kalender2025.Entities;
using Kalender2025.Repositories;
using Kalender2025.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Kalender2025.TEST
{
    public class CalendarEventsControllerTests
    {
        private readonly ApplicationDbContext _context;
        private readonly CalendarEventsController _controller;

        public CalendarEventsControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);

            var repo = new CalendarEventRepository(_context);
            var service = new CalendarService(repo);

            // Opprett en Mock ILogger
            var loggerMock = new Mock<ILogger<CalendarEventsController>>();

            // Controlleren krever både context og logger
            _controller = new CalendarEventsController(service, loggerMock.Object);
        }

        [Fact]
        public async Task GetEvents_ReturnsAllEvents()
        {
            // Arrange
            var now = DateTime.Now;
            var userId = "test-user";

            var calendarEvent = new CalendarEvent
            {
                Title = "Test Event",
                StartTime = now.AddHours(1),
                EndTime = now.AddHours(2),
                Date = now.Date,
                Description = "Testbeskrivelse",
                Location = "Testrom",
                IsRecurring = false,
                RecurrenceIntervalInWeeks = null,
                RecurrenceDurationInMonths = null,
                UserId = userId
            };

            _context.CalendarEvents.Add(calendarEvent);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetEventsForUser(userId);

            // Assert
            Assert.NotNull(result);
            var returned = Assert.IsAssignableFrom<IEnumerable<DTO.CalendarEventDto>>(result.Value);
            Assert.Single(returned);
            Assert.Equal("Test Event", returned.First().Title);
        }
    }
}