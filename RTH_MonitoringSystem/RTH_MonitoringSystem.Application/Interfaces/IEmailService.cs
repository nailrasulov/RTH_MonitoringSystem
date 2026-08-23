namespace RTH_MonitoringSystem.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string toEmail, string fullName, string resetLink);
        Task SendEmailConfirmationAsync(string toEmail, string fullName, string confirmationLink);
    }
}
