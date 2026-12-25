using System.ComponentModel.DataAnnotations;

namespace Disposito.Web.Components.Shared;

public class CredentialsForm
{
    [Required(ErrorMessage = "Enter an email address.")]
    public string EmailAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a password.")]
    public string Password { get; set; } = string.Empty;
}
