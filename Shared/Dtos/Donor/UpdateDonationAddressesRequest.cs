namespace Shared.Dtos.Donor;

public sealed record UpdateDonationAddressesRequest(List<Guid> AddressIds);