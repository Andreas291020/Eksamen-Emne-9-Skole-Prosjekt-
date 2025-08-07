using Kalender2025.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Kalender2025.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CalendarEvent> CalendarEvents { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }
        public DbSet<TaskStatusEntry> TaskStatuses { get; set; }
        public DbSet<UserPreference> UserPreferences { get; set; }
        public DbSet<EventGroup> EventGroups { get; set; }
/*
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Legg til eventuell videre konfigurasjon her, for eksempel constraints eller indekser.
        }
        */
    }
}