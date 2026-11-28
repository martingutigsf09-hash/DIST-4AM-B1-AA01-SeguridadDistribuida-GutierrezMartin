using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
namespace Notificaciones.Api.Services;
public sealed class SmtpOptions { public string Host { get; set; } = string.Empty; public int Port { get; set; } = 587; public string User { get; set; } = string.Empty; public string Password { get; set; } = string.Empty; public string From { get; set; } = string.Empty; }
public interface IEmailSender { Task SendAsync(string to, string subject, string html, CancellationToken ct); }
public sealed class SmtpEmailSender(IOptions<SmtpOptions> options) : IEmailSender
{
    public async Task SendAsync(string to, string subject, string html, CancellationToken ct)
    {
        var o = options.Value;
        if (string.IsNullOrWhiteSpace(o.Host) || string.IsNullOrWhiteSpace(o.From)) throw new InvalidOperationException("SMTP no está configurado en secretos locales.");
        var message = new MimeMessage(); message.From.Add(MailboxAddress.Parse(o.From)); message.To.Add(MailboxAddress.Parse(to)); message.Subject = subject; message.Body = new BodyBuilder { HtmlBody = html }.ToMessageBody();
        using var client = new SmtpClient(); await client.ConnectAsync(o.Host, o.Port, MailKit.Security.SecureSocketOptions.StartTls, ct); await client.AuthenticateAsync(o.User, o.Password, ct); await client.SendAsync(new SmtpSendRequest(message), ct); await client.DisconnectAsync(true, ct);
    }
}
