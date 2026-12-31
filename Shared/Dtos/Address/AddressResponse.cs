namespace Shared.Dtos.Address
{
    public sealed record AddressResponse(
        Guid Id,
        string City,
        string Governorate);
}