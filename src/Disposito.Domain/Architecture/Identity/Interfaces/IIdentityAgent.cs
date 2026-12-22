using Disposito.Domain.Architecture.Result;

namespace Disposito.Domain.Architecture.Identity.Interfaces;

public interface IIdentityAgent
{
    /// <summary>
    /// Checks the credentials of a user
    /// </summary>
    /// <param name="emailAddress">Email address of the user</param>
    /// <param name="password">Password of the user</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>User along with every role of it, or an Unauthorized error if the credentials are invalid or the user is locked out</returns>
    Task<Result<AuthenticatedUser>> Authenticate(
        string emailAddress,
        string password,
        CancellationToken ct
    );

    /// <summary>
    /// Creates a user and assigns it a role, both or neither being saved
    /// </summary>
    /// <param name="emailAddress">Email address, also used as the user name</param>
    /// <param name="password">Password of the user</param>
    /// <param name="role">Role to be assigned to the user</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Id of the created user, or a BadRequest error if the email or password is rejected</returns>
    Task<Result<int>> CreateUser(
        string emailAddress,
        string password,
        string role,
        CancellationToken ct
    );
}
