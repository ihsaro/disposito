namespace Disposito.SharedKernel.Contracts.Authentication;

public class ConfirmEmailRequest
{
    public required string Token { get; set; }
    public required int UserId { get; set; }
}
