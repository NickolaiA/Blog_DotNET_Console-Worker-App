using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

public interface ISmtpClient
{
    Task SendAsync(MailMessage message);
}

public sealed class SmtpClientWrapper : ISmtpClient
{
    private readonly AppSettings _settings;

    public SmtpClientWrapper(IOptions<AppSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendAsync(MailMessage message)
    {
        using var client = new SmtpClient(_settings.Smtp.Host, _settings.Smtp.Port)
        {
            EnableSsl = _settings.Smtp.UseSsl,
            Credentials = new NetworkCredential(_settings.Smtp.Username, _settings.Smtp.Password)
        };

        await client.SendMailAsync(message);
    }
}

public sealed class EmailService : IEmailService
{
    private readonly ISmtpClient _smtp;

    public EmailService(ISmtpClient smtp)
    {
        _smtp = smtp;
    }

    public async Task SendAsync(string from, string to, string subject, string body)
    {
        using var message = new MailMessage(from, to, subject, body);
        await _smtp.SendAsync(message);
    }
}
