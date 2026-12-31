using Shared.Enums;

namespace Shared.Dtos.Request;

public sealed record RequestFilter(
    BloodType? BloodType,
    int PageIndex = 1,
    int PageSize = 10);