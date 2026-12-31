using Shared.Enums;

namespace Shared.Dtos.Donor;

public sealed record DonorProfileResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string PhoneNumber,
    string? PictureUrl,
    DateOnly BirthDate,
    DateOnly? LastDonationDate,
    Gender Gender,
    BloodType BloodType,
    UserStatus Status,
    List<DonorAddressResponse> Addresses);