using System.ComponentModel.DataAnnotations;

namespace Disposito.Web.Components.Shared;

public class ChangePasswordForm
{
    [Required(ErrorMessage = "Enter your current password.")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a new password.")]
    public string NewPassword { get; set; } = string.Empty;

    // Only there to catch typing mistakes, so the API doesn't know about it.
    [Compare(nameof(NewPassword), ErrorMessage = "The passwords don't match.")]
    [Required(ErrorMessage = "Enter the new password again.")]
    public string PasswordConfirmation { get; set; } = string.Empty;
}
