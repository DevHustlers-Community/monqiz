using Shared.Enums;

namespace Shared.Dtos.User;

public sealed record UserSummaryResponse(
    Guid Id,
    string FullName,
    string Email,
    string PhoneNumber,
    BloodType BloodType,
    Gender Gender,
    UserStatus Status,
    string? PictureUrl,
    DateOnly? LastDonationDate);
