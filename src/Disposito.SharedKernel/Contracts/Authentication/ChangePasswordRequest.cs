namespace Disposito.SharedKernel.Contracts.Authentication;

public class ChangePasswordRequest
{
    public required string CurrentPassword { get; set; }
    public required string NewPassword { get; set; }
}
