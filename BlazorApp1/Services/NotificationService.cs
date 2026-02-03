using System;

namespace BlazorApp1.Services
{
    public enum NotificationType { Success, Info, Warning, Danger }

    public class NotificationService
    {
        public event Action<string, string, NotificationType>? OnShow;

        public void ShowNotification(string title, string message, NotificationType type = NotificationType.Success)
        {
            OnShow?.Invoke(title, message, type);
        }

        public void ShowSuccess(string message, string title = "Success")
        {
            ShowNotification(title, message, NotificationType.Success);
        }

        public void ShowError(string message, string title = "Error")
        {
            ShowNotification(title, message, NotificationType.Danger);
        }
    }
}
