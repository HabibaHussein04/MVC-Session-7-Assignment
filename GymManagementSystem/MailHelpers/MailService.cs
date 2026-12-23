using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace GymManagementSystem.MailHelpers;

public class MailService(IOptions<MailSettings> options, IWebHostEnvironment environment) : IMailService
{
    private readonly MailSettings _settings = options.Value;

    public async Task SendEmailAsync(Email email, CancellationToken ct = default)
    {
        var pickup = environment.IsDevelopment() && _settings.UseDevelopmentPickup;
        var message = new MimeMessage { Subject = email.Subject };
        var sender = pickup && string.IsNullOrWhiteSpace(_settings.Email) ? "gym-demo@example.test" : _settings.Email;
        message.From.Add(new MailboxAddress(_settings.DisplayName, sender));
        message.To.Add(MailboxAddress.Parse(email.To));
        message.Body = new TextPart("html") { Text = email.Body };

        // For a local assignment demonstration, deliver to a private filesystem
        // outbox, not a public endpoint. Real SMTP is opt-in via settings.
        if (pickup)
        {
            var directory = Path.Combine(environment.ContentRootPath, "DevelopmentMail");
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, $"{Guid.NewGuid():N}.eml");
            await using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await message.WriteToAsync(stream, ct);
            return;
        }

        if (string.IsNullOrWhiteSpace(_settings.Email) || string.IsNullOrWhiteSpace(_settings.Password))
            throw new InvalidOperationException("Supply SMTP credentials through user secrets or environment variables.");
        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_settings.Host, _settings.Port,
            _settings.Port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls, ct);
        await smtp.AuthenticateAsync(_settings.Email, _settings.Password, ct);
        await smtp.SendAsync(message, ct);
        await smtp.DisconnectAsync(true, ct);
    }
}
