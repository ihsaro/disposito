using System.ComponentModel.DataAnnotations;

namespace Disposito.Web.Components.Shared;

public class DeleteAccountForm
{
    [Required(ErrorMessage = "Enter your password.")]
    public string CurrentPassword { get; set; } = string.Empty;
}
