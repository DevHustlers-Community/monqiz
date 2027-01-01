using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using ServicesAbstraction.Interfaces.Email;
using Shared.Dtos.Mail;
using Shared.Setting;

namespace Services.Implementation;

public class EmailService(
    IEmailTemplateService _templateService,
    IOptions<EmailSettings> _options) : IEmailService
{
    public async Task SendOtpAsync(string to, string subject, OtpMail model)
    {
        var htmlBody = await _templateService.RenderAsync("OtpEmail", model);
        await SendAsync(to, subject, htmlBody);
    }

    public async Task SendResetPasswordAsync(string to, string subject, OtpMail model)
    {
        var htmlBody = await _templateService.RenderAsync("ResetPassword", model);
        await SendAsync(to, subject, htmlBody);
    }

    public async Task SendNewHospitalAsync(string to, string subject, NewHospitalMail model)
    {
        var htmlBody = await _templateService.RenderAsync("NewHospital", model);
        await SendAsync(to, subject, htmlBody);
    }

    private async Task SendAsync(string to, string subject, string htmlBody)
    {
        var settings = _options.Value;
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(settings.FromName, settings.FromEmail));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

        using var client = new SmtpClient();
        var secureOption = settings.UseSsl
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTlsWhenAvailable;

        await client.ConnectAsync(settings.Host, settings.Port, secureOption);
        if (!string.IsNullOrWhiteSpace(settings.FromEmail) && !string.IsNullOrWhiteSpace(settings.Password))
            await client.AuthenticateAsync(settings.FromEmail, settings.Password);

        await client.SendAsync(new SendRequest(message));
        await client.DisconnectAsync(true);
    }
}