namespace Shared.Dtos.Donor;

public class UpdateDonationAddressesRequest
{
    public List<Guid> AddressIds { get; set; } = [];
}