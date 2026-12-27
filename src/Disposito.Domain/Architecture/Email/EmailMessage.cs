namespace Disposito.Domain.Architecture.Email;

/// <summary>
/// Email to be sent, with a text version for the programs that do not show HTML
/// </summary>
public record EmailMessage(string Html, string Recipient, string Subject, string Text);
