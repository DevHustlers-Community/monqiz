namespace Shared.Dtos.Request
{
    public record RequestPaginationFilter(
        int PageIndex = 1,
        int PageSize = 10);
}