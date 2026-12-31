using Riok.Mapperly.Abstractions;

namespace Services.MappingProfiles
{
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
    public static partial class NotificationMapper
    {
        public static partial NotificationsResponse ToNotificationResponse(this Notifications notification);

        public static partial List<NotificationsResponse> ToNotificationResponses(this IEnumerable<Notifications> notifications);
    }
}