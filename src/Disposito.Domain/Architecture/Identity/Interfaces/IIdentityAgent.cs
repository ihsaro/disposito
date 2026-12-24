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

    /// <summary>
    /// Deletes a user, doing nothing if it is already gone
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="ct">Cancellation token</param>
    Task DeleteUser(int userId, CancellationToken ct);

    /// <summary>
    /// Gets a user
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>User along with every role of it, or a NotFound error if it does not exist</returns>
    Task<Result<UserAccount>> GetUser(int userId, CancellationToken ct);

    /// <summary>
    /// Gets every user, from the oldest to the newest
    /// </summary>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Users along with every role of theirs</returns>
    Task<IReadOnlyList<UserAccount>> ListUsers(CancellationToken ct);

    /// <summary>
    /// Makes a role the only one of a user, in place of any other it has
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="role">Role to be assigned to the user</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>User along with its new role, or a NotFound error if it does not exist</returns>
    Task<Result<UserAccount>> SetRole(int userId, string role, CancellationToken ct);
}
