using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using TalentoPlus.Application.Interfaces;

namespace TalentoPlus.Infrastructure.Email;

public class EmailSender : IEmailSender
{
    private readonly Settings _settings;

    public EmailSender(IOptions<Settings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendAsync(string to, string subject, string body)
    {
        using var client = new SmtpClient(_settings.Host, _settings.Port)
        {
            Credentials = new NetworkCredential(_settings.User, _settings.Password),
            EnableSsl = true
        };

        var mail = new MailMessage(_settings.From, to, subject, body);
        await client.SendMailAsync(mail);
    }
}