namespace Shared.Dtos.Address
{
    public class CityFilter
    {
        public string? Governorate { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
