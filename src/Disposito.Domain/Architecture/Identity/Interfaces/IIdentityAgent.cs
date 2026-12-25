using Disposito.Domain.Architecture.Result;

namespace Disposito.Domain.Architecture.Identity.Interfaces;

public interface IIdentityAgent
{
    /// <summary>
    /// Adds a role to the ones a user has, doing nothing if the user already has it
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="role">Role to be added</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>User along with every role of it, or a NotFound error if it does not exist</returns>
    Task<Result<UserAccount>> AddRole(int userId, string role, CancellationToken ct);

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
    /// Creates a user along with its roles, all or nothing being saved
    /// </summary>
    /// <param name="emailAddress">Email address, also used as the user name</param>
    /// <param name="password">Password of the user</param>
    /// <param name="roles">Roles to be assigned to the user</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Id of the created user, or a BadRequest error if the email or password is rejected</returns>
    Task<Result<int>> CreateUser(
        string emailAddress,
        string password,
        IReadOnlyList<string> roles,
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
}
