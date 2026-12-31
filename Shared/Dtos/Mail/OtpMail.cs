namespace Shared.Dtos.Mail
{
    public sealed record OtpMail(string FullName, string OTP, int ExpirationMinutes);
}