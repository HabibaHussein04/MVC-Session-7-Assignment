namespace GymManagementSystem.MailHelpers;

public interface IMailService
{
    Task SendEmailAsync(Email email, CancellationToken ct = default);
}
