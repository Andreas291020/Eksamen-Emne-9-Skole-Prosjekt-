namespace Kalender2025.Entities
{
    public class CalendarEvent
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";
        
        public DateTime Date { get; set; }
        
        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string Description { get; set; } = "";

        public string Location { get; set; } = "";

        public bool IsRecurring { get; set; } = false;

        public int? RecurrenceIntervalInWeeks { get; set; } = 0;

        public int? RecurrenceDurationInMonths { get; set; } = 3;
    
        public string UserId { get; set; } = string.Empty;
    }
}