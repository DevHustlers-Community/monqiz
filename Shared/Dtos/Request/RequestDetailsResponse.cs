using Shared.Dtos.Hospital;
using Shared.Enums;

namespace Shared.Dtos.Request;

public sealed record RequestDetailsResponse(
    Guid Id,
    BloodType BloodType,
    int UnitsNeeded,
    DateTime? RequiredDate,
    string? Details,
    string Status,
    HospitalResponse Hospital);