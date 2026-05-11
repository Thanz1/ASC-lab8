using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using ASC.Web.Configuration;
using Microsoft.Extensions.Options;

namespace ASC.Web.Services
{
    public class AuthMessageSender : IEmailSender
    {
        private readonly IOptions<ApplicationSettings> _options;

        public AuthMessageSender(IOptions<ApplicationSettings> options)
        {
            _options = options;
        }

        public async Task SendEmailAsync(string email, string subject, string message)
        {
            var smtpAccount = _options.Value.SMTPAccount;
            var smtpPassword = _options.Value.SMTPPassword;
            var smtpServer = _options.Value.SMTPServer;
            var smtpPort = _options.Value.SMTPPort;

            using (var client = new SmtpClient(smtpServer, smtpPort))
            {
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(smtpAccount, smtpPassword);
                client.EnableSsl = true;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(smtpAccount),
                    Subject = subject,
                    Body = message,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(email);

                try
                {
                    await client.SendMailAsync(mailMessage);
                }
                catch (System.Exception ex)
                {
                    // Log error but don't crash the application
                    System.Diagnostics.Debug.WriteLine($"Lỗi gửi mail: {ex.Message}");
                }
            }
        }
    }
}
