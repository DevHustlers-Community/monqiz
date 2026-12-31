using Shared.Dtos;
using Shared.Dtos.Notifications;

namespace Presentation.Controllers
{
    [Authorize]
    public class NotificationsController(
        INotificationService _notification,
        IValidator<NotificationFilter> _notificationFilterValidator) : ApiBaseController
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<NotificationsResponse>>>> GetUnread([FromQuery] NotificationFilter filter)
        {
            CheckValidator(_notificationFilterValidator, filter);
            return Ok(await _notification.GetUnreadNotifications(GetCurrentUserId(), filter));
        }

        [HttpGet("all")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<NotificationsResponse>>>> GetAll([FromQuery] NotificationFilter filter)
        {
            CheckValidator(_notificationFilterValidator, filter);
            return Ok(await _notification.GetAllNotifications(GetCurrentUserId(), filter));
        }

        [HttpPatch("{id:guid}/read")]
        public async Task<ActionResult<ApiResponse<bool>>> ReadNotification(Guid id)
           => Ok(await _notification.ReadNotification(GetCurrentUserId(), id));

        [HttpPatch("read-all")]
        public async Task<ActionResult<ApiResponse<bool>>> ReadAllNotifications()
           => Ok(await _notification.ReadAllNotifications(GetCurrentUserId()));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
            => Ok(await _notification.DeleteNotification(GetCurrentUserId(), id));

        [HttpDelete("all")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteAll()
           => Ok(await _notification.DeleteAllNotifications(GetCurrentUserId()));
    }
}