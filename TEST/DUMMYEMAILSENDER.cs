using Microsoft.AspNetCore.Identity.UI.Services;

namespace Kalender2025.TEST;

public class DummyEmailSender : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        Console.WriteLine($"📧 Sending email to: {email}, subject: {subject}");
        return Task.CompletedTask;
    }
}