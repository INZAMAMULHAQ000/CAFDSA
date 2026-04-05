using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using BlazorApp1.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorApp1.Hubs
{
    public class NotificationHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var httpContext = Context.GetHttpContext();
            var userIdQuery = httpContext?.Request.Query["userId"];
            var authToken = httpContext?.Request.Query["authToken"];

            if (string.IsNullOrEmpty(userIdQuery))
            {
                Context.Abort();
                return;
            }

            if (!int.TryParse(userIdQuery, out int requestedUserId))
            {
                Context.Abort();
                return;
            }

            if (!string.IsNullOrEmpty(authToken))
            {
                var expectedToken = GenerateAuthToken(requestedUserId);
                if (!string.Equals(authToken, expectedToken, System.StringComparison.Ordinal))
                {
                    Context.Abort();
                    return;
                }
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{requestedUserId}");
            await base.OnConnectedAsync();
        }

        public async Task SendNotificationToUser(int userId, object notification)
        {
            var httpContext = Context.GetHttpContext();
            var userIdQuery = httpContext?.Request.Query["userId"];
            
            if (!string.IsNullOrEmpty(userIdQuery) && int.TryParse(userIdQuery, out int callerUserId))
            {
                if (callerUserId != userId)
                {
                    return;
                }
            }

            await Clients.Group($"user-{userId}").SendAsync("ReceiveNotification", notification);
        }

        private string GenerateAuthToken(int userId)
        {
            var dateKey = DateTime.UtcNow.ToString("yyyyMMdd");
            var combined = $"notif-{userId}-{dateKey}-CAFSGSH2026";
            var hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(combined));
            return Convert.ToHexString(hash).Substring(0, 16);
        }
    }
}
