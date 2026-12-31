using Shared.Enums;

namespace Shared.Dtos.Request;

public sealed record RequestUpdateRequest(
    BloodType BloodType,
    int UnitsNeeded,
    DateTime? RequiredDate,
    string? Details);