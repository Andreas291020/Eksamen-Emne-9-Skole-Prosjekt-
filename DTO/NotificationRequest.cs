namespace Kalender2025.DTO
{
    public class NotificationRequest
    {
        public string RecipientEmail { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string Message { get; set; } = null!;
    }
}