namespace VMS_G4.Services
{
    public interface INotificationService
    {
        Task SendEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default);
    }
}
