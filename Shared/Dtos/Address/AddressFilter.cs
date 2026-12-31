namespace Shared.Dtos.Address
{
    public sealed record AddressFilter(
        string? Governorate,
        string? City,
        int PageIndex = 1,
        int PageSize = 10);
}