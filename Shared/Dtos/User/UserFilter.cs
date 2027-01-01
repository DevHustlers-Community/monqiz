using Shared.Enums;

namespace Shared.Dtos.User;

public sealed record UserFilter(
    string? Search = null,
    UserStatus? Status = null,
    BloodType? BloodType = null,
    int PageIndex = 1,
    int PageSize = 10);
