
// Services/INotificationService.cs
namespace OnlineLibrarySystem.Services
{
    public interface INotificationService
    {
        Task SendNotification(int userId, string title, string message, string type);
        Task<IEnumerable<Models.Notification>> GetUserNotifications(int userId);
        Task MarkAsRead(int notificationId);
    }
}
