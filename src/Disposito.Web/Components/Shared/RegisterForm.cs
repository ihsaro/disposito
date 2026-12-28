using System.ComponentModel.DataAnnotations;

namespace Disposito.Web.Components.Shared;

public class RegisterForm
{
    [Required(ErrorMessage = "Enter an email address.")]
    public string EmailAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a password.")]
    public string Password { get; set; } = string.Empty;

    // Only there to catch typing mistakes, so the API doesn't know about it.
    [Compare(nameof(Password), ErrorMessage = "The passwords don't match.")]
    [Required(ErrorMessage = "Enter the password again.")]
    public string PasswordConfirmation { get; set; } = string.Empty;
}
