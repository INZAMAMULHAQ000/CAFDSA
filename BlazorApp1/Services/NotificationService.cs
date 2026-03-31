using System;
using Microsoft.JSInterop;
using System.Threading.Tasks;
using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services
{
    public enum NotificationType { Success, Info, Warning, Danger }

    public class NotificationService
    {
        private readonly IJSRuntime _js;
        private readonly IDbContextFactory<CafmDbContext> _contextFactory;

        public NotificationService(IJSRuntime js, IDbContextFactory<CafmDbContext> contextFactory)
        {
            _js = js;
            _contextFactory = contextFactory;
        }

        public event Action<string, string, NotificationType>? OnShow;

        public void ShowNotification(string title, string message, NotificationType type = NotificationType.Success)
        {
            // Legacy event support
            OnShow?.Invoke(title, message, type);

            // JS Notification - Fire and forget
            _ = _js.InvokeVoidAsync("showAppNotification", title, message, type.ToString().ToLower());
        }

        public void ShowSuccess(string message, string title = "Success")
        {
            ShowNotification(title, message, NotificationType.Success);
        }

        public void ShowError(string message, string title = "Error")
        {
            ShowNotification(title, message, NotificationType.Danger);
        }

        public void ShowWarning(string message, string title = "Warning")
        {
            ShowNotification(title, message, NotificationType.Warning);
        }

        // --- NEW DB-BACKED NOTIFICATIONS ---

        public async Task CreateNotification(int userId, string title, string message, int? workOrderId = null)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                WorkOrderId = workOrderId,
                CreatedDate = DateTime.Now,
                IsRead = false
            };

            context.Notifications.Add(notification);
            await context.SaveChangesAsync();

            // Optionally show toast for the currently logged in user if they are the target
            // But usually this service is called by background logic
        }

        public async Task<List<Notification>> GetUnreadNotifications(int userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
        }

        public async Task<int> GetUnreadCount(int userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task MarkAsRead(int notificationId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var notification = await context.Notifications.FindAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                await context.SaveChangesAsync();
            }
        }

        public async Task MarkAllAsRead(int userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var unread = await context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var n in unread)
            {
                n.IsRead = true;
            }

            await context.SaveChangesAsync();
        }
    }
}
