namespace Disposito.Domain.Architecture.Identity.Interfaces;

public interface ITokenAgent
{
    /// <summary>
    /// Issues an access token for a user, holding every role of the user
    /// </summary>
    /// <param name="user">User to be issued an access token</param>
    /// <returns>Access token</returns>
    string CreateAccessToken(AuthenticatedUser user);
}
