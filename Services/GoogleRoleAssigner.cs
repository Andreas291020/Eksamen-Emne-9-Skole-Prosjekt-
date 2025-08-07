using Kalender2025.Entities;
using Microsoft.AspNetCore.Identity;

namespace Kalender2025.Services;

public class GoogleRoleAssigner
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly List<string> _adminEmails = new() { 
        "Joachim230@gmail.com",
        "janrogerk@hotmail.com",
        "amdreas.haugen@gmail.com" };

    public GoogleRoleAssigner(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task AssignRolesAsync(ApplicationUser user)
    {
        if (_adminEmails.Any(e => e.Equals(user.Email, StringComparison.OrdinalIgnoreCase)) &&
            !await _userManager.IsInRoleAsync(user, "Admin"))
        {
            await _userManager.AddToRoleAsync(user, "Admin");
        }
    }
}