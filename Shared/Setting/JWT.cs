namespace Shared.Setting;

public sealed record JWT(
    string Issuer,
    string Audience,
    string SecretKey,
    double ExpirationInMinutes);