namespace Shared.Dtos.Address
{
    public sealed record GovernorateFilter(
        int PageIndex = 1,
        int PageSize = 10);
}