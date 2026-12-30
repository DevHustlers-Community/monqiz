using Shared.Dtos.Address;

namespace Shared.Dtos.Hospital
{
    public record HospitalResponse(Guid Id,
        string PhoneNumber,
        string LocationUrl,
        string Email,
        string Name,
        AddressResponse Address);
}