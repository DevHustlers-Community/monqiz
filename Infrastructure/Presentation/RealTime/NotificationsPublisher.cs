using Microsoft.AspNetCore.SignalR;
using Presentation.Hubs;
using Shared.Dtos.Notifications;

namespace Presentation.RealTime
{
    public class NotificationsPublisher(IHubContext<NotificationHub> hub) : INotificationPublisher
    {
        public const string ReceiveNotificationMethod = "ReceiveNotification";

        public async Task PublishAsync(Guid userId, NotificationsResponse notifications)
            => await hub.Clients.User(userId.ToString())
                .SendAsync(ReceiveNotificationMethod, notifications);
    }
}