namespace Shared.Dtos.Hospital;

public sealed record HospitalUpdateRequest(
    string PhoneNumber,
    string Name,
    string Email);