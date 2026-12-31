namespace Shared.Dtos.Hospital;

public sealed record PendingHospitalFilter(
    int PageIndex = 1,
    int PageSize = 10);