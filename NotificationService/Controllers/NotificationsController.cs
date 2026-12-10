using Microsoft.AspNetCore.Mvc;
using NotificationService.Models;
using NotificationService.Services;

namespace NotificationService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationManager _notificationManager;

    public NotificationsController(INotificationManager notificationManager)
    {
        _notificationManager = notificationManager;
    }

    [HttpPost]
    public ActionResult<NotificationResponse> Send([FromBody] NotificationRequest request)
    {
        var result = _notificationManager.Send(request);

        if (!result.Sent)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}