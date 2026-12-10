using NotificationService.Models;

namespace NotificationService.Services;

public interface INotificationManager
{
    NotificationResponse Send(NotificationRequest request);
}