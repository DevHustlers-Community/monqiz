namespace Shared.Dtos.Address
{
    public sealed record AddressCreateRequest(
        string City,
        string Governorate);
}