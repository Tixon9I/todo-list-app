using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using TodoListApp.Services.Interfaces;

namespace TodoListApp.Services.DatabaseServices;

/// <summary>
/// Service for sending emails using SMTP.
/// </summary>
public class EmailService : IEmailService
{
    private readonly IConfiguration configuration;

    /// <summary>
    /// Initializes a new instance of the <see cref="EmailService"/> class.
    /// </summary>
    /// <param name="configuration">The application configuration.</param>
    public EmailService(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    /// <inheritdoc/>
    public async Task SendEmailAsync(string toEmail, string subject, string message)
    {
        var host = this.configuration["EmailSettings:Host"];
        var portString = this.configuration["EmailSettings:Port"];
        var port = int.TryParse(portString, out var parsedPort) ? parsedPort : 2525;
        var user = this.configuration["EmailSettings:Username"];
        var pass = this.configuration["EmailSettings:Password"];

        if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            throw new InvalidOperationException("Email settings are missing in appsettings.json");
        }

        using var client = new SmtpClient(host, port);
        client.Credentials = new NetworkCredential(user, pass);
        client.EnableSsl = true;

        using var mailMessage = new MailMessage();
        mailMessage.From = new MailAddress("noreply@todomanager.com", "TodoManager Security");
        mailMessage.Subject = subject;
        mailMessage.Body = message;
        mailMessage.IsBodyHtml = true;
        mailMessage.To.Add(toEmail);

        await client.SendMailAsync(mailMessage);
    }
}
