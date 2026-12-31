using Shared.Enums;

namespace Shared.Dtos.Auth;

public record RegisterRequest(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Password,
    DateOnly BirthDate,
    Gender Gender,
    BloodType BloodType);