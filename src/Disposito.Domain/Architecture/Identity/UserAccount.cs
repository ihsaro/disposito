namespace Disposito.Domain.Architecture.Identity;

public record UserAccount(string EmailAddress, IReadOnlyList<string> Roles, int UserId);
