namespace Shared.Dtos.Notifications;

public sealed record NotificationsResponse(
    Guid Id,
    string Message,
    string Title,
    bool IsRead,
    DateTime CreateAt);