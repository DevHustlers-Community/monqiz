using Shared.Dtos;
using Shared.Dtos.Notifications;
using Shared.Dtos.Result;

namespace ServicesAbstraction.Interfaces
{
    public interface INotificationService
    {
        Task CreateNotificationToBloodDonationRequest(Guid requestId);

        Task<ApiResponse<PagenatedResult<NotificationsResponse>>> GetAllNotifications(Guid userId, NotificationFilter filter);

        Task<ApiResponse<PagenatedResult<NotificationsResponse>>> GetUnreadNotifications(Guid userId, NotificationFilter filter);

        Task<ApiResponse<bool>> ReadNotification(Guid userId, Guid notificationId);

        Task<ApiResponse<bool>> ReadAllNotifications(Guid userId);

        Task<ApiResponse<bool>> DeleteNotification(Guid userId, Guid notificationId);

        Task<ApiResponse<bool>> DeleteAllNotifications(Guid userId);
    }
}