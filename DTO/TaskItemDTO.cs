namespace Kalender2025.DTO
{
    public class TaskItemDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Planned";
        public DateTime? DueDate { get; set; }
    }
}