using System.Collections.Concurrent;
using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace WebBanHang.Services;

public sealed class DevEmailPreviewStore
{
    private readonly ConcurrentDictionary<string, string> _latestLinks = new(StringComparer.OrdinalIgnoreCase);

    public void SetLink(string email, string url) => _latestLinks[email] = url;

    public string? GetLink(string email) => _latestLinks.TryGetValue(email, out var url) ? url : null;
}

public class SmtpEmailSender(
    IConfiguration configuration,
    ILogger<SmtpEmailSender> logger) : IEmailSender
{
    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(configuration["Smtp:Host"]) &&
        !string.IsNullOrWhiteSpace(configuration["Smtp:Username"]) &&
        !string.IsNullOrWhiteSpace(configuration["Smtp:Password"]);

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var host = configuration["Smtp:Host"];
        var username = configuration["Smtp:Username"];
        var password = configuration["Smtp:Password"];

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "SMTP chua duoc cau hinh. Email mo phong gui toi {Email} | Tieu de: {Subject} | Noi dung: {Body}",
                email, subject, htmlMessage);
            return;
        }

        var port = configuration.GetValue<int?>("Smtp:Port") ?? 587;
        var enableSsl = configuration.GetValue<bool?>("Smtp:EnableSsl") ?? true;
        var fromAddress = configuration["Smtp:From"] ?? username;
        var fromName = configuration["Smtp:FromName"] ?? "KovaTech Store";

        using var message = new MailMessage
        {
            From = new MailAddress(fromAddress, fromName, Encoding.UTF8),
            Subject = subject,
            SubjectEncoding = Encoding.UTF8,
            Body = htmlMessage,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = true
        };
        message.To.Add(email);

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = enableSsl,
            Credentials = new NetworkCredential(username, password)
        };

        await client.SendMailAsync(message);
        logger.LogInformation("Da gui email '{Subject}' toi {Email} qua SMTP {Host}:{Port}", subject, email, host, port);
    }
}
