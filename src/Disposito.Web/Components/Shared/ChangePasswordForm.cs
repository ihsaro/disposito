using System.ComponentModel.DataAnnotations;

namespace Disposito.Web.Components.Shared;

public class ChangePasswordForm
{
    [Required(ErrorMessage = "Enter your current password.")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a new password.")]
    public string NewPassword { get; set; } = string.Empty;
}
