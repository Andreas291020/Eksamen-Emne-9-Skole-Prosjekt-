using Kalender2025.DTO;
using Kalender2025.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kalender2025.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly NotificationService _notificationService;

        public NotificationsController(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost("email")]
        public async Task<IActionResult> SendEmailNotification([FromBody] NotificationRequest request)
        {
            await _notificationService.SendEmailNotificationAsync(request.RecipientEmail, request.Subject, request.Message);
            return Ok("E-post sendt!");
        }
    }
}