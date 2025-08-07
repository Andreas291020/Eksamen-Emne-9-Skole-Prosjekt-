namespace Kalender2025.DTO
{
    public class CalendarEventDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public DateTime Date { get; set; }  // Format: "yyyy-MM-dd"
        public string StartTime { get; set; } = ""; // Format: "HH:mm"
        public string EndTime { get; set; } = ""; // Format: "HH:mm"
        public string Description { get; set; } = "";
        public string Location { get; set; } = "";
        public bool IsRecurring { get; set; }
        public int? RecurrenceIntervalInWeeks { get; set; }
        public int? RecurrenceDurationInMonths { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}