using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kalender2025.Entities
{
    public class EventGroup
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public Guid GroupId { get; set; } = Guid.NewGuid(); 


        [ForeignKey("CalendarEvent")]
        public int CalendarEventId { get; set; }

        public CalendarEvent? CalendarEvent { get; set; }
        
        // test
    }
}