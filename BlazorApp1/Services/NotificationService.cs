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
        public void ShowInfo(string message, string title = "Info") => ShowNotification(title, message, NotificationType.Info);

        // --- NEW DB-BACKED NOTIFICATIONS ---

        public async Task CreateNotification(int userId, string title, string message, string type = "General", int? workOrderId = null)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            
            var user = await context.UserAccounts.FindAsync(userId);
            if (user != null && !ShouldSendNotification(user, type))
            {
                return;
            }
            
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

        private bool ShouldSendNotification(UserAccount user, string type)
        {
            return type switch
            {
                "Assignment" => user.NotifyOnAssignment,
                "SLA" => user.NotifyOnSLABreach,
                "Status" => user.NotifyOnCompletion,
                "Document" => user.NotifyOnDocument,
                "Requirement" => user.NotifyOnRequirement,
                _ => true
            };
        }

        public async Task UpdateNotificationPreferences(int userId, bool assignment, bool sla, bool completion, bool document, bool requirement)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var user = await context.UserAccounts.FindAsync(userId);
            if (user != null)
            {
                user.NotifyOnAssignment = assignment;
                user.NotifyOnSLABreach = sla;
                user.NotifyOnCompletion = completion;
                user.NotifyOnDocument = document;
                user.NotifyOnRequirement = requirement;
                user.ModifiedDate = DateTime.Now;
                await context.SaveChangesAsync();
            }
        }

        public async Task<UserAccount?> GetUserWithPreferences(int userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.UserAccounts.FindAsync(userId);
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

        public async Task<NotificationResult> GetFilteredNotifications(int userId, NotificationFilter filter)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            
            var query = context.Notifications
                .Where(n => n.UserId == userId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Type))
            {
                query = query.Where(n => n.Type == filter.Type);
            }

            if (filter.IsRead.HasValue)
            {
                query = query.Where(n => n.IsRead == filter.IsRead.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.ToLower();
                query = query.Where(n => 
                    n.Title.ToLower().Contains(term) || 
                    n.Message.ToLower().Contains(term));
            }

            if (filter.DateFrom.HasValue)
            {
                query = query.Where(n => n.CreatedDate >= filter.DateFrom.Value);
            }

            if (filter.DateTo.HasValue)
            {
                query = query.Where(n => n.CreatedDate <= filter.DateTo.Value);
            }

            if (filter.RelatedWorkOrderId.HasValue)
            {
                query = query.Where(n => n.RelatedWorkOrderId == filter.RelatedWorkOrderId.Value);
            }

            var totalCount = await query.CountAsync();

            var notifications = await query
                .OrderByDescending(n => n.CreatedDate)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new NotificationResult
            {
                Notifications = notifications,
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<int> GetFilteredCount(int userId, NotificationFilter filter)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            
            var query = context.Notifications
                .Where(n => n.UserId == userId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Type))
            {
                query = query.Where(n => n.Type == filter.Type);
            }

            if (filter.IsRead.HasValue)
            {
                query = query.Where(n => n.IsRead == filter.IsRead.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.ToLower();
                query = query.Where(n => 
                    n.Title.ToLower().Contains(term) || 
                    n.Message.ToLower().Contains(term));
            }

            if (filter.DateFrom.HasValue)
            {
                query = query.Where(n => n.CreatedDate >= filter.DateFrom.Value);
            }

            if (filter.DateTo.HasValue)
            {
                query = query.Where(n => n.CreatedDate <= filter.DateTo.Value);
            }

            if (filter.RelatedWorkOrderId.HasValue)
            {
                query = query.Where(n => n.RelatedWorkOrderId == filter.RelatedWorkOrderId.Value);
            }

            return await query.CountAsync();
        }

        public async Task<List<string>> GetNotificationTypes(int userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Notifications
                .Where(n => n.UserId == userId)
                .Select(n => n.Type)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync();
        }
    }
}

