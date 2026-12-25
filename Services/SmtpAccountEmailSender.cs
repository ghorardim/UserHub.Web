using System.Net;
using Microsoft.Extensions.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MailKit;

namespace UserHub.Web.Services;

public sealed class SmtpSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
}

public class SmtpAccountEmailSender : IAccountEmailSender
{
    private readonly SmtpSettings _settings;
    private readonly ILogger<SmtpAccountEmailSender> _logger;

    public SmtpAccountEmailSender(
        IOptions<SmtpSettings> settings,
        ILogger<SmtpAccountEmailSender> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendConfirmationEmailAsync(string toEmail, string confirmationLink)
    {
        if (string.IsNullOrWhiteSpace(_settings.Host) || string.IsNullOrWhiteSpace(_settings.FromEmail))
        {
            _logger.LogInformation("Confirmation link for {Email}: {Link}", toEmail, confirmationLink);
            return;
        }

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(_settings.FromEmail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = "Confirm your email - UserHub";
        message.Body = new BodyBuilder
        {
            TextBody = $"Please confirm your account by clicking this link:\n{confirmationLink}"
        }.ToMessageBody();

        // using var logger = new MailKit.ProtocolLogger(Console.OpenStandardOutput());
        // using var client = new SmtpClient(logger);
        using var client = new SmtpClient();
        client.CheckCertificateRevocation = false;

        var socketOptions = _settings.Port == 465
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        await client.ConnectAsync(_settings.Host, _settings.Port, socketOptions);

        if (!string.IsNullOrWhiteSpace(_settings.Username))
        {
            await client.AuthenticateAsync(_settings.Username, _settings.Password);
        }

        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}