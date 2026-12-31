namespace Shared.Dtos.Request;

public sealed record RequestPaginationFilter(
    int PageIndex = 1,
    int PageSize = 10);