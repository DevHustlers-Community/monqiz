using Shared.Dtos.Address;

namespace Shared.Dtos.Hospital;

public sealed record HospitalCreateRequest(
    string? PhoneNumber,
    string LocationUrl,
    string? Email,
    string Name,
   AddressCreateRequest Address);