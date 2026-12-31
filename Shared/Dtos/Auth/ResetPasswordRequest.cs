namespace Shared.Dtos.Auth;

public sealed record ResetPasswordRequest(string Email, string OtpCode, string NewPassword);