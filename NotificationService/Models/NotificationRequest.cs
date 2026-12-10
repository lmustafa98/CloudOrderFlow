namespace NotificationService.Models;

public class NotificationRequest
{
    public string Recipient { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}