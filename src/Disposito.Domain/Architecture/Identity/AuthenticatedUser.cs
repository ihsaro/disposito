namespace Disposito.Domain.Architecture.Identity;

public record AuthenticatedUser(
    string EmailAddress,
    IReadOnlyList<string> Roles,
    string SessionStamp,
    int UserId
);
