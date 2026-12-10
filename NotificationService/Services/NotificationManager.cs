using NotificationService.Models;

namespace NotificationService.Services;

public class NotificationManager : INotificationManager
{
    public NotificationResponse Send(NotificationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Recipient))
        {
            return new NotificationResponse
            {
                Sent = false,
                StatusMessage = "Recipient is required."
            };
        }

        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return new NotificationResponse
            {
                Sent = false,
                StatusMessage = "Message is required."
            };
        }

        Console.WriteLine($"Notification sent to {request.Recipient}: {request.Message}");

        return new NotificationResponse
        {
            Sent = true,
            StatusMessage = $"Notification successfully sent to {request.Recipient}."
        };
    }
}