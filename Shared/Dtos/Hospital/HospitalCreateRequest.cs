using Shared.Dtos.Address;

namespace Shared.Dtos.Hospital
{
    public record HospitalCreateRequest(
        string? PhoneNumber,
        string LocationUrl,
        string? Email,
        string Name,
       AddressCreateRequest Address);
}