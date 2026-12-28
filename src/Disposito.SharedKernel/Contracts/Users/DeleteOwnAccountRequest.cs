namespace Disposito.SharedKernel.Contracts.Users;

public class DeleteOwnAccountRequest
{
    public required string CurrentPassword { get; set; }
}
