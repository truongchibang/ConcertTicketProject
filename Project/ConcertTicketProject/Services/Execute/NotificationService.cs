using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net.Mail;
using VMS_G4.Models.ViewModels;
namespace VMS_G4.Services.Impl
{
    public class NotificationService : INotificationService
    {
        private readonly EmailSettings _email;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(IOptions<EmailSettings> emailOptions, ILogger<NotificationService> logger)
        {
            _email = emailOptions.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_email.FromName ?? "System", _email.FromEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            var body = new BodyBuilder { HtmlBody = htmlBody };
            message.Body = body.ToMessageBody();

            try
            {
                using var client = new MailKit.Net.Smtp.SmtpClient();
                var secureSocket = _email.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto;
                await client.ConnectAsync(_email.SmtpServer, _email.SmtpPort, secureSocket, cancellationToken);
                if (!string.IsNullOrWhiteSpace(_email.UserName))
                {
                    await client.AuthenticateAsync(_email.UserName, _email.Password, cancellationToken);
                }

                await client.SendAsync(message, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);
                _logger.LogInformation("Email sent to {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
                throw;
            }
        }
    }
}
