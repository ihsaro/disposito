namespace Disposito.Domain.Architecture.Email.Interfaces;

public interface IEmailAgent
{
    /// <summary>
    /// Sends an email
    /// </summary>
    /// <param name="email">Email to be sent</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Ok once the SMTP server has accepted the email, or an InternalServerError error if it could not be sent</returns>
    Task<Result.Result> Send(EmailMessage email, CancellationToken ct);

    /// <summary>
    /// Asks to send an email that anyone can request, which is allowed once per minute for each
    /// recipient so that nobody can flood its inbox
    /// </summary>
    /// <param name="recipient">Email address, whether or not it has an account</param>
    /// <returns>Boolean if the email can be sent or not</returns>
    bool TryReserve(string recipient);
}
