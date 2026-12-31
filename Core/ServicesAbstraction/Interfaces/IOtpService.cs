namespace ServicesAbstraction.Interfaces;

public interface IOtpService
{
    Task<string> CreateOtp(Guid userId, string email);

    Task SendOtp(Guid userId, string email, bool isResetPassword = false);

    Task<bool> VerifyOtp(Guid userId, string otp, bool confirmEmail = false);
}