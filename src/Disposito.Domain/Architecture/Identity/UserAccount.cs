namespace Disposito.Domain.Architecture.Identity;

public record UserAccount(
    string EmailAddress,
    bool IsAwaitingApproval,
    bool IsEmailConfirmed,
    IReadOnlyList<string> Roles,
    int UserId
);
