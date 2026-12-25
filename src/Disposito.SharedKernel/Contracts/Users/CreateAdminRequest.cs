namespace Disposito.SharedKernel.Contracts.Users;

public class CreateAdminRequest
{
    public required string EmailAddress { get; set; }
    public required string Password { get; set; }
}
