using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace BlazorApp1.Hubs
{
    public class NotificationHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var userId = Context.GetHttpContext()?.Request.Query["userId"];
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{userId}");
            }
            await base.OnConnectedAsync();
        }

        public async Task SendNotificationToUser(int userId, object notification)
        {
            await Clients.Group($"user-{userId}").SendAsync("ReceiveNotification", notification);
        }
    }
}
