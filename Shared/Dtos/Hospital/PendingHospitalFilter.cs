namespace Shared.Dtos.Hospital
{
    public record PendingHospitalFilter(
        int PageIndex = 1,
        int PageSize = 10);
}