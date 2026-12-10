namespace NotificationService.Models;

public class NotificationResponse
{
    public bool Sent { get; set; }
    public string StatusMessage { get; set; } = string.Empty;
}