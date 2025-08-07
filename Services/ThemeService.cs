using System.Security.Claims;
using Kalender2025.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;

namespace Kalender2025.Services;

public class ThemeService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly AuthenticationStateProvider _authProvider;

    public string Theme { get; private set; } = "light";
    public bool IsLoaded { get; private set; } = false;

    public ThemeService(IServiceProvider serviceProvider, AuthenticationStateProvider authProvider)
    {
        _serviceProvider = serviceProvider;
        _authProvider = authProvider;
    }

    public async Task LoadThemeAsync()
    {
        var userId = await GetUserIdAsync();
        if (userId == null) return;

        using var scope = _serviceProvider.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IUserPreferenceRepository>();

        Theme = await repo.GetThemeAsync(userId);
        IsLoaded = true;
    }

    public async Task ToggleThemeAsync()
    {
        var userId = await GetUserIdAsync();
        if (userId == null) return;

        Theme = Theme == "light" ? "dark" : "light";

        using var scope = _serviceProvider.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IUserPreferenceRepository>();

        await repo.SetThemeAsync(userId, Theme);
    }

    private async Task<string?> GetUserIdAsync()
    {
        var authState = await _authProvider.GetAuthenticationStateAsync();
        return authState.User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    public bool IsDarkMode => Theme == "dark";
}