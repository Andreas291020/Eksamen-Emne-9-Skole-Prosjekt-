using Kalender2025.Hubs;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.SignalR;
using MimeKit;

namespace Kalender2025.Services
{
    public class NotificationService
    {
        private readonly string? _smtpServer;
        private readonly int _smtpPort;
        private readonly string? _smtpUser;
        private readonly string? _smtpPass;
        private readonly string? _fromEmail;
        private readonly string? _fromName;
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(IConfiguration config, IHubContext<NotificationHub> hubContext)
        {
            _smtpServer = config["NotificationSettings:SmtpServer"];
            _smtpPort = int.Parse(config["NotificationSettings:SmtpPort"] ?? string.Empty);
            _smtpUser = config["NotificationSettings:SmtpUser"];
            _smtpPass = config["NotificationSettings:SmtpPass"];
            _fromEmail = config["NotificationSettings:FromEmail"];
            _fromName = config["NotificationSettings:FromName"];
            _hubContext = hubContext;
        }

        public async Task SendEmailNotificationAsync(string recipientEmail, string subject, string message)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(_fromName, _fromEmail));
                email.To.Add(new MailboxAddress(recipientEmail, recipientEmail));
                email.Subject = subject;
                email.Body = new TextPart("html") { Text = $"<p>{message}</p>" };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_smtpServer, _smtpPort, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_smtpUser, _smtpPass);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message); 
            }
        }

        public async Task SendRealtimeNotificationAsync(string userId, string message)
        {
            await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", message);
        }
    }
}