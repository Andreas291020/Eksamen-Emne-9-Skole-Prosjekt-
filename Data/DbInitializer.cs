using Kalender2025.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Kalender2025.Data;

public class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = serviceProvider.GetRequiredService<ILogger<DbInitializer>>();
        await context.Database.MigrateAsync();

        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        string[] roleNames = { "Admin", "User" };

        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (result.Succeeded)
                    logger.LogInformation("✅ Rolle '{Role}' opprettet.", roleName);
                else
                    logger.LogWarning("⚠️ Kunne ikke opprette rolle '{Role}': {Errors}", roleName, string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        var adminEmails = new List<string>
        {
            "Joachim230@gmail.com",
            "janrogerk@hotmail.com",
            "amdreas.haugen@gmail.com"
        };

        foreach (var email in adminEmails)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user != null && !await userManager.IsInRoleAsync(user, "Admin"))
            {
                var result = await userManager.AddToRoleAsync(user, "Admin");
                if (result.Succeeded)
                    logger.LogInformation("🛡️ Tildelte Admin-rolle til {Email}", email);
                else
                    logger.LogWarning("⚠️ Kunne ikke tildele rolle til {Email}: {Errors}", email, string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        // Sørg for at standard TaskStatuses finnes i databasen
        var defaultStatuses = new[] { "Planned", "InProgress", "Completed", "Cancelled" };

        var existingStatusNames = await context.TaskStatuses
            .Select(s => s.Name)
            .ToListAsync();

        var missingStatuses = defaultStatuses
            .Except(existingStatusNames)
            .Select(name => new TaskStatusEntry { Name = name });

        if (missingStatuses.Any())
        {
            context.TaskStatuses.AddRange(missingStatuses);
            await context.SaveChangesAsync();
            logger.LogInformation("Lagt til manglende TaskStatuses: {Statuses}", string.Join(", ", missingStatuses.Select(s => s.Name)));
        }
    }
}
