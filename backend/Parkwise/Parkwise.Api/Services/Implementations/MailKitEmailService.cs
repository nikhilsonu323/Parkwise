using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Parkwise.Api.Options;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Services.Implementations;

public class MailKitEmailService(IOptions<SmtpOptions> options, ILogger<MailKitEmailService> logger) : IEmailService
{
    private readonly SmtpOptions _smtp = options.Value;

    public async Task<bool> SendPasswordResetOtpAsync(string toEmail, string fullName, string otp, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_smtp.Host) || string.IsNullOrWhiteSpace(_smtp.FromEmail))
        {
            logger.LogWarning("SMTP is not configured. Password reset OTP for {Email} was not emailed.", toEmail);
            return false;
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_smtp.FromName, _smtp.FromEmail));
        message.To.Add(new MailboxAddress(fullName, toEmail));
        message.Subject = "Parkwise — Password Reset OTP";
        message.Body = new TextPart("plain")
        {
            Text = $"Hi {fullName},\n\nYour Parkwise password reset OTP is: {otp}\nThis code expires in 15 minutes.\n\nIf you did not request this, please ignore this email."
        };

        using var client = new SmtpClient();
        var secureSocket = _smtp.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTlsWhenAvailable;
        await client.ConnectAsync(_smtp.Host, _smtp.Port, secureSocket, ct);

        if (!string.IsNullOrWhiteSpace(_smtp.Username))
            await client.AuthenticateAsync(_smtp.Username, _smtp.Password, ct);

        await client.SendAsync(message, ct);
        await client.DisconnectAsync(true, ct);
        return true;
    }
}
