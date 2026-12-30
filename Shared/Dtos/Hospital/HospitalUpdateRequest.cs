namespace Shared.Dtos.Hospital
{
    public record HospitalUpdateRequest(
        string PhoneNumber,
        string Name,
        string Email);
}