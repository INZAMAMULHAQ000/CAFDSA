using System;

namespace BlazorApp1.Services
{
    public class NotificationService
    {
        public event Action<string, string>? OnShow;

        public void ShowSuccess(string message, string title = "Success")
        {
            OnShow?.Invoke(message, title);
        }
    }
}
