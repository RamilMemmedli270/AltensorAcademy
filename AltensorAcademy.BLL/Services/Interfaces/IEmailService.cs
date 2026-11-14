namespace AltensorAcademy.BLL.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendWelcomeEmailAsync(string toEmail, string fullName, CancellationToken cancellationToken = default);
        Task SendEmailVerificationCodeAsync(string toEmail, string fullName, string code, CancellationToken cancellationToken = default);
        Task SendPasswordResetCodeAsync(string toEmail, string fullName, string code, CancellationToken cancellationToken = default);
    }
}
