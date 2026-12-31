using Shared.Dtos.Notifications;

namespace ServicesAbstraction.Interfaces
{
    public interface INotificationPublisher
    {
        Task PublishAsync(Guid userId, NotificationsResponse notifications);
    }
}