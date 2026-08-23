using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RTH_MonitoringSystem.Application.Interfaces;
using System.Net;
using System.Net.Mail;

namespace RTH_MonitoringSystem.Infrastructure.Email
{
    public class SmtpEmailService : IEmailService
    {
        private readonly ILogger<SmtpEmailService> _logger;
        private readonly SmtpSettings _smtpSettings;

        public SmtpEmailService(ILogger<SmtpEmailService> logger, IOptions<SmtpSettings> smtpSettings)
        {
            _logger = logger;
            _smtpSettings = smtpSettings.Value;
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string fullName, string resetLink)
        {
            var body = EmailTemplateBuilder.BuildActionEmail(
                fullName, "Salam", "Şifrənizi sıfırlamaq üçün tələb göndərdiniz.",
                "Şifrəni sıfırla", resetLink, "Bu link 15 dəqiqə ərzində aktivdir.");

            await SendAsync(toEmail, "Şifrə sıfırlama tələbi", body);
        }

        public async Task SendEmailConfirmationAsync(string toEmail, string fullName, string confirmationLink)
        {
            var body = EmailTemplateBuilder.BuildActionEmail(
                fullName, "Xoş gəldiniz", "Qeydiyyatı tamamlamaq üçün email ünvanınızı təsdiqləyin.",
                "Email-i təsdiqlə", confirmationLink, "Bu link 24 saat ərzində aktivdir.");

            await SendAsync(toEmail, "Email ünvanınızı təsdiqləyin", body);
        }

        private async Task SendAsync(string toEmail, string subject, string htmlBody)
        {
            try
            {
                using var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
                {
                    Credentials = new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password),
                    EnableSsl = true
                };

                var message = new MailMessage
                {
                    From = new MailAddress(_smtpSettings.FromEmail, _smtpSettings.FromName),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };
                message.To.Add(toEmail);

                await client.SendMailAsync(message);
                _logger.LogInformation("Email göndərildi: {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email göndərilə bilmədi: {Email}", toEmail);
                throw;
            }
        }
    }
}
