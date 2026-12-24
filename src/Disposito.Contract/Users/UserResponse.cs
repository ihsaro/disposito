namespace Disposito.Contract.Users;

public record UserResponse(string EmailAddress, IReadOnlyList<string> Roles, int UserId);
