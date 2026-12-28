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
    /// Lets a user who was awaiting approval use its account, doing nothing if it already can
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>User along with every role of it, or a NotFound error if it does not exist</returns>
    Task<Result<UserAccount>> ApproveUser(int userId, CancellationToken ct);

    /// <summary>
    /// Checks the credentials of a user
    /// </summary>
    /// <param name="emailAddress">Email address of the user</param>
    /// <param name="password">Password of the user</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>User along with every role of it, an Unauthorized error if the credentials are invalid, or if the user is locked out or awaiting approval, or a Forbidden error if they are valid but the email is not confirmed yet</returns>
    Task<Result<AuthenticatedUser>> Authenticate(
        string emailAddress,
        string password,
        CancellationToken ct
    );

    /// <summary>
    /// Changes the password of a user who knows the current one, ending every session of the user
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="currentPassword">Password the user has until now</param>
    /// <param name="newPassword">Password replacing it</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>User to start a new session with, or a BadRequest error if either password is rejected or the user is locked out</returns>
    Task<Result<AuthenticatedUser>> ChangePassword(
        int userId,
        string currentPassword,
        string newPassword,
        CancellationToken ct
    );

    /// <summary>
    /// Checks the password of a user who is already logged in, before something that can't be undone
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="password">Password of the user</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Ok, or a BadRequest error if the password is wrong or the user is locked out</returns>
    Task<Result.Result> CheckPassword(int userId, string password, CancellationToken ct);

    /// <summary>
    /// Confirms that the email address of a user is its own
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="token">Token sent to the email address</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Ok, or a BadRequest error if the token is invalid or too old</returns>
    Task<Result.Result> ConfirmEmail(int userId, string token, CancellationToken ct);

    /// <summary>
    /// Issues a token for confirming the email address of a user, valid for 24 hours
    /// </summary>
    /// <param name="userId">Id of the user, who has to exist</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Token, to be sent to that email address only</returns>
    Task<string> CreateEmailConfirmationToken(int userId, CancellationToken ct);

    /// <summary>
    /// Issues a token for choosing the password of a user, valid for 1 hour and until the password changes
    /// </summary>
    /// <param name="userId">Id of the user, who has to exist</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Token, to be sent to the email address of the user only</returns>
    Task<string> CreatePasswordResetToken(int userId, CancellationToken ct);

    /// <summary>
    /// Creates a user along with its roles, all or nothing being saved
    /// </summary>
    /// <param name="emailAddress">Email address, also used as the user name</param>
    /// <param name="password">Password of the user, or null for the user to choose it with a token</param>
    /// <param name="roles">Roles to be assigned to the user</param>
    /// <param name="isAwaitingApproval">Whether an admin has to approve the user before it can log in</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Id of the created user, or a BadRequest error if the email or password is rejected</returns>
    Task<Result<int>> CreateUser(
        string emailAddress,
        string? password,
        IReadOnlyList<string> roles,
        bool isAwaitingApproval,
        CancellationToken ct
    );

    /// <summary>
    /// Deletes a user, doing nothing if it is already gone
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="ct">Cancellation token</param>
    Task DeleteUser(int userId, CancellationToken ct);

    /// <summary>
    /// Finds the user having an email address
    /// </summary>
    /// <param name="emailAddress">Email address of the user</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>User along with every role of it, or null if there is none</returns>
    Task<UserAccount?> FindUser(string emailAddress, CancellationToken ct);

    /// <summary>
    /// Gets a user
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>User along with every role of it, or a NotFound error if it does not exist</returns>
    Task<Result<UserAccount>> GetUser(int userId, CancellationToken ct);

    /// <summary>
    /// Checks whether a session can go on, which ends as soon as the password changes, or the user loses a role or is deleted
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="sessionStamp">Stamp the user had when the session started</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Boolean if the session can go on or not</returns>
    Task<bool> IsSessionValid(int userId, string sessionStamp, CancellationToken ct);

    /// <summary>
    /// Gets every user, from the oldest to the newest
    /// </summary>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Users along with every role of theirs</returns>
    Task<IReadOnlyList<UserAccount>> ListUsers(CancellationToken ct);

    /// <summary>
    /// Takes a role away from a user, ending every session of the user as these still have it. Does nothing
    /// if the user does not have the role.
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="role">Role to be taken away</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>User along with every role left, or a NotFound error if it does not exist</returns>
    Task<Result<UserAccount>> RemoveRole(int userId, string role, CancellationToken ct);

    /// <summary>
    /// Changes the password of a user who got a token by email, ending every session of the user. As this
    /// proves that the email address is its own, it is confirmed too, and any lockout is lifted.
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <param name="token">Token sent to the email address</param>
    /// <param name="newPassword">Password replacing the current one, if there is one</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Ok, or a BadRequest error if the token is invalid or too old, or if the password is rejected</returns>
    Task<Result.Result> ResetPassword(
        int userId,
        string token,
        string newPassword,
        CancellationToken ct
    );
}
