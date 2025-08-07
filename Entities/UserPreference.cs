namespace Kalender2025.Entities;

public class UserPreference
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string ThemePreference { get; set; } = "light";
}