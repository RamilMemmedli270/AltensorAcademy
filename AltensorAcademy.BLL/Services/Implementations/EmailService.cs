using AltensorAcademy.BLL.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace AltensorAcademy.BLL.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string fullName, CancellationToken cancellationToken = default)
        {
            var safeName = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(fullName) ? "İstifadəçi" : fullName);
            var subject = "Altensor Academy-ə xoş gəlmisiniz!";
            var body = $@"
<!DOCTYPE html>
<html>
<body style=""margin:0; padding:24px; background:#F1F5F9; font-family:Arial, sans-serif; color:#0F172A;"">
  <div style=""max-width:560px; margin:0 auto; background:#FFFFFF; border-radius:16px; overflow:hidden; border:1px solid #E2E8F0;"">
    <div style=""background:#090E25; padding:24px 28px; text-align:center;"">
      <h2 style=""margin:0; color:#FFFFFF; font-size:22px;"">Altensor <span style=""color:#818CF8;"">Academy</span></h2>
    </div>
    <div style=""padding:28px;"">
      <h3 style=""margin:0 0 12px; font-size:19px; color:#0F172A;"">Salam, {safeName}!</h3>
      <p style=""margin:0 0 14px; font-size:15px; line-height:1.65; color:#334155;"">
        <strong>Altensor Academy</strong>-ə xoş gəlmisiniz! Qeydiyyatınız uğurla tamamlandı.
      </p>
      <p style=""margin:0 0 22px; font-size:15px; line-height:1.65; color:#334155;"">
        Artıq tədris proqramlarımızla tanış ola, seçdiyiniz kurslara müraciət edə və şəxsi profilinizdən müraciətlərinizin statusunu izləyə bilərsiniz.
      </p>
      <div style=""text-align:center; margin:24px 0;"">
        <a href=""https://altensoracademy.com/courses.html"" style=""display:inline-block; background:#5D5FEF; color:#FFFFFF; text-decoration:none; padding:12px 24px; border-radius:10px; font-weight:700; font-size:14px;"">
          Tədris Proqramlarına Bax
        </a>
      </div>
      <hr style=""border:none; border-top:1px solid #E2E8F0; margin:22px 0;"">
      <p style=""margin:0; font-size:13px; color:#64748B; line-height:1.6;"">
        Sualınız olarsa bizimlə əlaqə saxlaya bilərsiniz:<br>
        Telefon: +994 10 472 75 78 &bull; E-poçt: info@altensoracademy.com
      </p>
    </div>
  </div>
</body>
</html>";

            await SendEmailAsync(toEmail, subject, body, cancellationToken);
        }

        public async Task SendEmailVerificationCodeAsync(string toEmail, string fullName, string code, CancellationToken cancellationToken = default)
        {
            var subject = "Altensor Academy — E-poçt Təsdiq Kodu";
            var body = BuildCodeEmailHtml(
                fullName,
                "Qeydiyyatınızı tamamlamaq və hesabınızı aktivləşdirmək üçün aşağıdakı 6 rəqəmli təsdiq kodunu daxil edin:",
                code);
            await SendEmailAsync(toEmail, subject, body, cancellationToken);
        }

        public async Task SendPasswordResetCodeAsync(string toEmail, string fullName, string code, CancellationToken cancellationToken = default)
        {
            var subject = "Altensor Academy — Şifrə Yeniləmə Kodu";
            var body = BuildCodeEmailHtml(
                fullName,
                "Şifrənizi yeniləmək üçün aşağıdakı 6 rəqəmli təsdiq kodunu daxil edin:",
                code);
            await SendEmailAsync(toEmail, subject, body, cancellationToken);
        }

        private static string BuildCodeEmailHtml(string fullName, string introText, string code)
        {
            var safeName = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(fullName) ? "İstifadəçi" : fullName);
            var safeCode = WebUtility.HtmlEncode(code);
            return $@"
<!DOCTYPE html>
<html>
<body style=""margin:0; padding:24px; background:#F1F5F9; font-family:Arial, sans-serif; color:#0F172A;"">
  <div style=""max-width:560px; margin:0 auto; background:#FFFFFF; border-radius:16px; overflow:hidden; border:1px solid #E2E8F0;"">
    <div style=""background:#090E25; padding:24px 28px; text-align:center;"">
      <h2 style=""margin:0; color:#FFFFFF; font-size:22px;"">Altensor <span style=""color:#818CF8;"">Academy</span></h2>
    </div>
    <div style=""padding:28px;"">
      <h3 style=""margin:0 0 12px; font-size:19px; color:#0F172A;"">Salam, {safeName}!</h3>
      <p style=""margin:0 0 18px; font-size:15px; line-height:1.65; color:#334155;"">
        {WebUtility.HtmlEncode(introText)}
      </p>
      <div style=""background:#EEF2FF; border:1px dashed #5D5FEF; border-radius:12px; padding:18px; text-align:center; margin:20px 0;"">
        <span style=""font-size:32px; font-weight:800; letter-spacing:8px; color:#4338CA;"">{safeCode}</span>
      </div>
      <p style=""margin:0 0 14px; font-size:14px; color:#64748B;"">
        Bu kod <strong>15 dəqiqə</strong> ərzində etibarlıdır. Əgər bu sorğunu siz göndərməmisinizsə, bu məktubu nəzərə almayın.
      </p>
    </div>
  </div>
</body>
</html>";
        }

        private async Task SendEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken)
        {
            var host = _configuration["Smtp:Host"];
            var port = int.TryParse(_configuration["Smtp:Port"], out var p) ? p : 587;
            var enableSsl = !bool.TryParse(_configuration["Smtp:EnableSsl"], out var ssl) || ssl;
            var fromEmail = _configuration["Smtp:Email"];
            var password = _configuration["Smtp:Password"];
            var fromName = _configuration["Smtp:FromName"] ?? "Altensor Academy";

            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(fromEmail) || string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning("SMTP konfiqurasiyası tam deyil, e-poçt göndərilmədi: {ToEmail}", toEmail);
                return;
            }

            try
            {
                using var message = new MailMessage
                {
                    From = new MailAddress(fromEmail, fromName, Encoding.UTF8),
                    Subject = subject,
                    SubjectEncoding = Encoding.UTF8,
                    Body = htmlBody,
                    BodyEncoding = Encoding.UTF8,
                    IsBodyHtml = true
                };
                message.To.Add(toEmail);

                using var client = new SmtpClient(host, port)
                {
                    EnableSsl = enableSsl,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromEmail, password),
                    Timeout = 15000
                };

                cancellationToken.ThrowIfCancellationRequested();
                await client.SendMailAsync(message, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "E-poçt göndərilərkən xəta baş verdi: {ToEmail}", toEmail);
            }
        }
    }
}
