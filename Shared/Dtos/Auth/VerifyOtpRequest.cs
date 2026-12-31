namespace Shared.Dtos.Auth;

public sealed record VerifyOtpRequest(string Recipient, string Otp);