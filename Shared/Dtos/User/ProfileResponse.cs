using Shared.Enums;

namespace Shared.Dtos.User
{
    public sealed record ProfileResponse(
       Guid Id,
       string FirstName,
       string LastName,
       string FullName,
       string? Email,
       string PhoneNumber,
       DateOnly BirthDate,
       string? PhotoUrl,
       BloodType Blood);
}