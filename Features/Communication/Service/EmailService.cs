using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;
using SystemManagementSystem.DTO;
using SystemManagementSystem.Features.Communication.Interface;

namespace SystemManagementSystem.Features.Communication.Service
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettingsOptions)
        {
            _emailSettings = emailSettingsOptions.Value;
        }

        public async Task SendEmailAsync(string toEmail,string subject,string bodyHtml,CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_emailSettings.SmtpServer))
            {
                throw new InvalidOperationException("SMTP Server is not configured.");
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;
            message.Body = new TextPart(TextFormat.Html) { Text = bodyHtml };

            using var smtp = new SmtpClient();
            var socketOptions = _emailSettings.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto;
            await smtp.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, socketOptions, cancellationToken);

            if (!string.IsNullOrEmpty(_emailSettings.Username))
            {
                await smtp.AuthenticateAsync(_emailSettings.Username, _emailSettings.Password, cancellationToken);
            }

            await smtp.SendAsync(message, cancellationToken);
            await smtp.DisconnectAsync(true, cancellationToken);
        }
    }
}
