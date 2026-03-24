using System;
using Microsoft.JSInterop;
using System.Threading.Tasks;

namespace BlazorApp1.Services
{
    public enum NotificationType { Success, Info, Warning, Danger }

    public class NotificationService
    {
        private readonly IJSRuntime _js;

        public NotificationService(IJSRuntime js)
        {
            _js = js;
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
    }
}
