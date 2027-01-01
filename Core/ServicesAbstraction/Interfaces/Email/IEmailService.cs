using Shared.Dtos.Mail;

namespace ServicesAbstraction.Interfaces.Email
{
    public interface IEmailService
    {
        Task SendOtpAsync(string to, string subject, OtpMail model);

        Task SendResetPasswordAsync(string to, string subject, OtpMail model);

        Task SendNewHospitalAsync(string to, string subject, NewHospitalMail model);
    }
}