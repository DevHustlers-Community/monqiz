using Shared.Enums;

namespace Shared.Dtos.Request;

public sealed record RequestCreateRequest(
    BloodType BloodType,
    int UnitsNeeded,
    DateTime? RequiredDate,
    string? Details,
    Guid HospitalId);