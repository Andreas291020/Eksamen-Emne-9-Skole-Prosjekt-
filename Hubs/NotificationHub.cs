using Microsoft.AspNetCore.SignalR;

namespace Kalender2025.Hubs
{
    public class NotificationHub : Hub
    {
        public async Task SendGlobalNotification(string message)
        {
            await Clients.All.SendAsync("ReceiveGlobalNotification", message);
        }
        public async Task SendPersonalNotification(string userId, string message)
        {
            await Clients.User(userId).SendAsync("ReceivePersonalNotification", message);
        }
        
        public async Task NotifyEventOrTaskUpdated()
        {
            await Clients.All.SendAsync("UpdateEventsOrTasks");
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}