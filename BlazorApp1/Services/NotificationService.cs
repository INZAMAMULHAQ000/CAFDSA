using System;
using Microsoft.JSInterop;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using BlazorApp1.Hubs;

namespace BlazorApp1.Services
{
    public enum NotificationType { Success, Info, Warning, Danger }

    public class NotificationService
    {
        private readonly IJSRuntime _js;
        private readonly IDbContextFactory<CafmDbContext> _contextFactory;
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(
            IJSRuntime js, 
            IDbContextFactory<CafmDbContext> contextFactory,
            IHubContext<NotificationHub> hubContext)
        {
            _js = js;
            _contextFactory = contextFactory;
            _hubContext = hubContext;
        }

        public event Action<string, string, NotificationType>? OnShow;

        public void ShowNotification(string title, string message, NotificationType type = NotificationType.Success)
        {
            // Legacy event support
            OnShow?.Invoke(title, message, type);

            // JS Notification - Fire and forget
            _ = _js.InvokeVoidAsync("showAppNotification", title, message, type.ToString().ToLower());
        }

        public void ShowSuccess(string message, string title = "Success") => ShowNotification(title, message, NotificationType.Success);
        public void ShowError(string message, string title = "Error") => ShowNotification(title, message, NotificationType.Danger);
        public void ShowWarning(string message, string title = "Warning") => ShowNotification(title, message, NotificationType.Warning);

        // --- NEW DB-BACKED NOTIFICATIONS ---

        public async Task CreateNotification(int userId, string title, string message, string type = "General", int? workOrderId = null)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                RelatedWorkOrderId = workOrderId,
                CreatedDate = DateTime.Now,
                IsRead = false
            };

            context.Notifications.Add(notification);
            await context.SaveChangesAsync();

            // Push via SignalR (we send a DTO or the object itself if lightweight)
            await _hubContext.Clients.Group($"user-{userId}").SendAsync("ReceiveNotification", new {
                Id = notification.Id,
                Title = notification.Title,
                Message = notification.Message,
                Type = notification.Type,
                RelatedWorkOrderId = notification.RelatedWorkOrderId,
                CreatedDate = notification.CreatedDate,
                IsRead = notification.IsRead
            });
        }

        public async Task<List<Notification>> GetLatestNotifications(int userId, int limit = 10)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedDate)
                .Take(limit)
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

