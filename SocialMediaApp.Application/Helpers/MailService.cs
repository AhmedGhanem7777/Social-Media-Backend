using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using SocialMediaApp.Application.DTOs.Settings;
using SocialMediaApp.Application.Utilities;
using System.Text.RegularExpressions;

namespace SocialMediaApp.Application.Helpers;

public class MailService(IOptions<MailSettings> options) : IMailService
{
    private readonly MailSettings _settings = options.Value;

    // Asynchronously sends an email based on the provided email DTO.
    public async Task SendAsync(Email email, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(email);

        if (string.IsNullOrWhiteSpace(email.To))
            throw new ArgumentException("Recipient email address cannot be empty.");

        // Support multiple recipients separated by commas or semicolons
        var toAddresses = email.To
            .Split([',', ';'], StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .ToList();

        if (toAddresses.Count == 0)
            throw new ArgumentException("No valid recipient addresses were provided.");

        // Create and configure the MIME message
        var mail = new MimeMessage();

        var displayName = string.IsNullOrWhiteSpace(_settings.DisplayName)
            ? _settings.Email
            : _settings.DisplayName;

        mail.From.Add(new MailboxAddress(displayName, _settings.Email));

        // Add all valid recipients to the message
        foreach (var addr in toAddresses)
        {
            if (!MailboxAddress.TryParse(addr, out var toAddr))
                throw new ArgumentException($"Invalid recipient address: {addr}");
            mail.To.Add(toAddr);
        }

        mail.Subject = email.Subject ?? string.Empty;

        // Build the message body, detecting if it contains HTML tags
        var builder = new BodyBuilder();
        var body = email.Body ?? string.Empty;

        bool isHtml = Regex.IsMatch(body, @"<[^>]+>");
        if (isHtml) builder.HtmlBody = body;
        else builder.TextBody = body;

        mail.Body = builder.ToMessageBody();

        // Connect, authenticate, and send via async SMTP client
        using var smtp = new SmtpClient();
        try
        {
            var secure = _settings.Port == 465
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;

            await smtp.ConnectAsync(_settings.Host, _settings.Port, secure, cancellationToken);

            if (!string.IsNullOrEmpty(_settings.Password))
                await smtp.AuthenticateAsync(_settings.Email, _settings.Password, cancellationToken);

            await smtp.SendAsync(mail, cancellationToken);
        }
        finally
        {
            // Ensure the connection is closed even if an error occurs
            if (smtp.IsConnected)
                await smtp.DisconnectAsync(true, cancellationToken);
        }
    }
}
