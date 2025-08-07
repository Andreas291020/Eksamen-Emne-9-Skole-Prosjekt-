using System.ComponentModel.DataAnnotations;

namespace Kalender2025.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        public string Status { get; set; } = "Pending";
        
        [Required]
        public string UserId { get; set; } = string.Empty;
    }
}