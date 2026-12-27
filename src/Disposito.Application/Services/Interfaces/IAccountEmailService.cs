using Disposito.Domain.Architecture.Result;

namespace Disposito.Application.Services.Interfaces;

/// <summary>
/// Sends the emails holding a link for an account, each being able to fail with an InternalServerError
/// </summary>
public interface IAccountEmailService
{
    Task<Result> SendConfirmation(string emailAddress, int userId, CancellationToken ct);
    Task<Result> SendInvitation(string emailAddress, int userId, CancellationToken ct);
    Task<Result> SendPasswordReset(string emailAddress, int userId, CancellationToken ct);
}
