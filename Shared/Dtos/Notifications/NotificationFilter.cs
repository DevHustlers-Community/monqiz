namespace Shared.Dtos.Notifications
{
    public record NotificationFilter(
        int PageIndex = 1,
        int PageSize = 10);
}