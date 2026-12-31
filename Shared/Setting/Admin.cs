namespace Shared.Setting;

public sealed record Admin(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string PhoneNumber);