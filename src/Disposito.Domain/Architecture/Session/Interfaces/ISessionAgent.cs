namespace Disposito.Domain.Architecture.Session.Interfaces;

public interface ISessionAgent
{
    /// <summary>
    /// Id of the authenticated user making the current request
    /// </summary>
    int UserId { get; }

    /// <summary>
    /// Checks whether the user making the current request has a role, and is not acting with another one
    /// </summary>
    /// <param name="role">Role to be checked</param>
    /// <returns>Boolean if the user has the role or not</returns>
    bool IsInRole(string role);
}
