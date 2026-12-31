using Shared.Enums;

namespace Shared.Dtos.Donor;

public sealed record UpdateDonorProfileRequest(
    string FirstName,
    string LastName,
    string PhoneNumber,
    DateOnly BirthDate,
    DateOnly? LastDonationDate,
    Gender Gender,
    BloodType BloodType,
    UserStatus Status);