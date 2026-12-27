namespace Disposito.SharedKernel.Contracts.Authentication;

public class ResetPasswordRequest
{
    public required string NewPassword { get; set; }
    public required string Token { get; set; }
    public required int UserId { get; set; }
}
