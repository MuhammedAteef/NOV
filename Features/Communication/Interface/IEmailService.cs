namespace SystemManagementSystem.Features.Communication.Interface
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string bodyHtml, CancellationToken cancellationToken = default);
    }
}