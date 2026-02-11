using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace API_AQUAGLISSE.Infrastructure;
public class EmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var email = new MimeMessage();
        email.From.Add(new MailboxAddress("Aquaglisse", _config["SMTP:Username"]));
        email.To.Add(new MailboxAddress("", to));
        email.Subject = subject;

        email.Body = new TextPart("html")
        {
            Text = body
        };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_config["SMTP:Host"], int.Parse(_config["SMTP:Port"]), SecureSocketOptions.StartTls);

        await smtp.AuthenticateAsync(_config["SMTP:Username"], _config["SMTP:Password"]);
        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }
}
