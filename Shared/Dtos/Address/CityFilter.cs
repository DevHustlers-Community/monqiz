namespace Shared.Dtos.Address
{
    public sealed record CityFilter(
        string Governorate,
        int PageIndex = 1,
        int PageSize = 10);
}