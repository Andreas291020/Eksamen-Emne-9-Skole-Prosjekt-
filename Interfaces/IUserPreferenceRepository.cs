namespace Kalender2025.Interfaces;

public interface IUserPreferenceRepository
{
    Task<string> GetThemeAsync(string userId);
    Task SetThemeAsync(string userId, string themePreference);
}