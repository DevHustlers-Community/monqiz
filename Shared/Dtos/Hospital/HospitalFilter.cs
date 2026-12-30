namespace Shared.Dtos.Hospital
{
    public record HospitalFilter(
        string? Governorate,
        string? City,
        int PageIndex = 1,
        int PageSize = 10);
}