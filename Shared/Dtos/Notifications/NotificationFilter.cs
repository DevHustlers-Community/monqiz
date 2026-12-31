namespace Shared.Dtos.Notifications;

public sealed record NotificationFilter(
    int PageIndex = 1,
    int PageSize = 10);