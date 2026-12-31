namespace Shared.Dtos.Donor;

public sealed record DonorAddressResponse(
    Guid Id,
    string City,
    string Governorate);