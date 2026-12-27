using System.Threading.RateLimiting;
using Disposito.Domain.Architecture.Email;
using Disposito.Domain.Architecture.Email.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.SharedKernel.Constants;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Disposito.Infrastructure.Email;

/// <summary>
/// Sends emails through any SMTP server. There has to be a single instance of it, as it remembers who
/// just got an email.
/// </summary>
public class EmailAgent(IOptions<EmailOptions> emailOptions, ILogger<EmailAgent> logger)
    : IEmailAgent
{
    // Port on which the connection is encrypted from the start, instead of once it is open.
    private const int ImplicitTlsPort = 465;

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);

    private readonly PartitionedRateLimiter<string> _limiter = PartitionedRateLimiter.Create<
        string,
        string
    >(
        recipient =>
            RateLimitPartition.GetFixedWindowLimiter(
                recipient,
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 1,
                    Window = TimeSpan.FromMinutes(1),
                }
            ),
        StringComparer.OrdinalIgnoreCase
    );

    public async Task<Result> Send(EmailMessage email, CancellationToken ct)
    {
        var options = emailOptions.Value;

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(Timeout);

        try
        {
            using var message = new MimeMessage();
            message.From.Add(new MailboxAddress(options.SenderName, options.SenderAddress));
            message.To.Add(MailboxAddress.Parse(email.Recipient));
            message.Subject = email.Subject;
            message.Body = new BodyBuilder
            {
                HtmlBody = email.Html,
                TextBody = email.Text,
            }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(
                options.Host,
                options.Port,
                GetSecurity(options),
                timeout.Token
            );

            if (!string.IsNullOrEmpty(options.Username))
                await client.AuthenticateAsync(options.Username, options.Password, timeout.Token);

            await client.SendAsync(new SendRequest(message), timeout.Token);
            await client.DisconnectAsync(quit: true, timeout.Token);

            return new Ok();
        }
        catch (Exception exception) when (!ct.IsCancellationRequested)
        {
            logger.LogError(exception, "Could not send the email '{Subject}'.", email.Subject);

            return new Error(Errors.EmailNotSent, ErrorType.InternalServerError);
        }
    }

    public bool TryReserve(string recipient)
    {
        using var lease = _limiter.AttemptAcquire(recipient);

        return lease.IsAcquired;
    }

    private static SecureSocketOptions GetSecurity(EmailOptions options) =>
        options switch
        {
            { UseTls: false } => SecureSocketOptions.None,
            { Port: ImplicitTlsPort } => SecureSocketOptions.SslOnConnect,
            _ => SecureSocketOptions.StartTls,
        };
}
