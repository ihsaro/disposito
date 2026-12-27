namespace Disposito.SharedKernel.Contracts.Users;

public record UserResponse(
    string EmailAddress,
    bool IsEmailConfirmed,
    IReadOnlyList<string> Roles,
    int UserId
);
