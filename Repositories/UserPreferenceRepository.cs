using Kalender2025.Data;
using Kalender2025.Entities;
using Kalender2025.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Kalender2025.Repositories;

public class UserPreferenceRepository : IUserPreferenceRepository
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public UserPreferenceRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<string> GetThemeAsync(string userId)
    {
        await using var context = _contextFactory.CreateDbContext();
        var pref = await context.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId);

        return pref?.ThemePreference ?? "light";
    }

    public async Task SetThemeAsync(string userId, string themePreference)
    {
        await using var context = _contextFactory.CreateDbContext();

        Console.WriteLine($"📦 Saving theme '{themePreference}' for user {userId}");

        var pref = await context.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (pref == null)
        {
            Console.WriteLine("🆕 No preference found. Creating new.");
            context.UserPreferences.Add(new UserPreference
            {
                UserId = userId,
                ThemePreference = themePreference
            });
        }
        else
        {
            Console.WriteLine("🔄 Updating existing preference.");
            pref.ThemePreference = themePreference;
        }

        await context.SaveChangesAsync();
    }
}