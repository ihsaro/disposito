using System.Net;
using Disposito.Application.Services.Interfaces;
using Disposito.Domain.Architecture.Email;
using Disposito.Domain.Architecture.Email.Interfaces;
using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Architecture.Result;
using Microsoft.Extensions.Options;

namespace Disposito.Application.Services;

internal class AccountEmailService(
    IEmailAgent emailAgent,
    IOptions<EmailOptions> emailOptions,
    IIdentityAgent identityAgent
) : IAccountEmailService
{
    // Pages of the website.
    private const string ConfirmEmailPage = "confirm-email";
    private const string ResetPasswordPage = "reset-password";

    public async Task<Result> SendConfirmation(
        string emailAddress,
        int userId,
        CancellationToken ct
    )
    {
        var token = await identityAgent.CreateEmailConfirmationToken(userId, ct);

        var email = CreateEmail(
            emailAddress,
            subject: "Confirm your email",
            text: "Thanks for joining Disposito. Confirm that this is your email, and you can start taking pictures.",
            action: "Confirm my email",
            link: CreateLink(ConfirmEmailPage, userId, token),
            note: "The link works for 24 hours. If you didn't sign up, you can ignore this email."
        );

        return await emailAgent.Send(email, ct);
    }

    public async Task<Result> SendInvitation(string emailAddress, int userId, CancellationToken ct)
    {
        var token = await identityAgent.CreatePasswordResetToken(userId, ct);

        var email = CreateEmail(
            emailAddress,
            subject: "You're now an admin on Disposito",
            text: "An admin created an account for you, so that you can manage the events too. Choose a password to start using it.",
            action: "Choose my password",
            link: CreateLink(ResetPasswordPage, userId, token),
            note: "The link works for 1 hour. After that, get a new one with \"Forgot your password?\" on the login page."
        );

        return await emailAgent.Send(email, ct);
    }

    public async Task<Result> SendPasswordReset(
        string emailAddress,
        int userId,
        CancellationToken ct
    )
    {
        var token = await identityAgent.CreatePasswordResetToken(userId, ct);

        var email = CreateEmail(
            emailAddress,
            subject: "Choose a new password",
            text: "Someone asked for a new password for your Disposito account. If it was you, choose it now.",
            action: "Choose a new password",
            link: CreateLink(ResetPasswordPage, userId, token),
            note: "The link works for 1 hour. If it wasn't you, ignore this email and your password stays the same."
        );

        return await emailAgent.Send(email, ct);
    }

    private static EmailMessage CreateEmail(
        string recipient,
        string subject,
        string text,
        string action,
        string link,
        string note
    ) =>
        new(
            Html: CreateHtml(
                WebUtility.HtmlEncode(subject),
                WebUtility.HtmlEncode(text),
                WebUtility.HtmlEncode(action),
                WebUtility.HtmlEncode(link),
                WebUtility.HtmlEncode(note)
            ),
            Recipient: recipient,
            Subject: subject,
            Text: $"""
            {text}

            {action}:
            {link}

            {note}
            """
        );

    // Email programs ignore most style sheets, hence the styles being on the elements themselves.
    private static string CreateHtml(
        string title,
        string text,
        string action,
        string link,
        string note
    ) => $"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>{title}</title>
        </head>
        <body style="margin: 0; padding: 40px 20px; background: #ffffff; color: #1b1b1f; font-family: system-ui, -apple-system, 'Segoe UI', sans-serif; font-size: 16px; line-height: 1.5;">
            <div style="max-width: 440px; margin: 0 auto;">
                <p style="margin: 0 0 32px; font-weight: 600;">Disposito</p>
                <h1 style="margin: 0 0 12px; font-size: 24px; line-height: 1.25;">{title}</h1>
                <p style="margin: 0 0 28px;">{text}</p>
                <p style="margin: 0 0 28px;"><a href="{link}" style="display: inline-block; padding: 12px 20px; background: #1b1b1f; border-radius: 8px; color: #ffffff; font-weight: 500; text-decoration: none;">{action}</a></p>
                <p style="margin: 0; color: #6d6d75; font-size: 14px;">{note}</p>
            </div>
        </body>
        </html>
        """;

    private string CreateLink(string page, int userId, string token) =>
        $"{emailOptions.Value.WebsiteUrl.TrimEnd('/')}/{page}?userId={userId}&token={Uri.EscapeDataString(token)}";
}
