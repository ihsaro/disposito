namespace Disposito.SharedKernel.Contracts.Authentication;

public class RegisterRequest
{
    public required string EmailAddress { get; set; }
    public required string Password { get; set; }
}
