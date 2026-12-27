namespace Disposito.SharedKernel.Contracts.Authentication;

public class ResendConfirmationRequest
{
    public required string EmailAddress { get; set; }
}
