using System.ComponentModel.DataAnnotations;

namespace Disposito.Web.Components.Shared;

public class ResetPasswordForm
{
    [Required(ErrorMessage = "Enter a password.")]
    public string Password { get; set; } = string.Empty;
}
