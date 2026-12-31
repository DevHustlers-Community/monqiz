using Shared.Enums;

namespace Shared.Dtos.User
{
    public sealed record UpdateProfileRequest(
        string FirstName,
        string LastName,
        BloodType Blood);
}