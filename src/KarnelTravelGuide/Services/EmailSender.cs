using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Options;

namespace KarnelTravelGuide.Services;

/// <summary>Sends an HTML email to one person.</summary>
public interface IEmailSender
{
    Task SendAsync(string toAddress, string toName, string subject, string htmlBody);
}

/// <summary>
/// Sends mail with System.Net.Mail. Uses the SMTP server from EmailSettings, or, when no
/// server is configured, writes the message as an .eml file into EmailSettings.PickupFolder.
/// </summary>
public class SmtpEmailSender : IEmailSender
{
    private readonly EmailSettings _settings;
    private readonly IWebHostEnvironment _env;

    public SmtpEmailSender(IOptions<EmailSettings> settings, IWebHostEnvironment env)
    {
        _settings = settings.Value;
        _env = env;
    }

    public async Task SendAsync(string toAddress, string toName, string subject, string htmlBody)
    {
        using var message = new MailMessage
        {
            From = new MailAddress(_settings.FromAddress, _settings.FromName),
            Subject = subject,
            SubjectEncoding = Encoding.UTF8,
            Body = htmlBody,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = true
        };
        message.To.Add(new MailAddress(toAddress, toName));

        using var client = new SmtpClient();
        if (string.IsNullOrWhiteSpace(_settings.SmtpHost))
        {
            // No mail server configured: save the email as a file (handy for testing and demos)
            var folder = Path.Combine(_env.ContentRootPath, _settings.PickupFolder);
            Directory.CreateDirectory(folder);
            client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
            client.PickupDirectoryLocation = folder;
        }
        else
        {
            client.Host = _settings.SmtpHost;
            client.Port = _settings.SmtpPort;
            client.EnableSsl = _settings.EnableSsl;
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            if (!string.IsNullOrEmpty(_settings.Username))
                client.Credentials = new NetworkCredential(_settings.Username, _settings.Password);
        }

        await client.SendMailAsync(message);
    }
}
