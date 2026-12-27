using System.ComponentModel.DataAnnotations;

namespace Disposito.Web.Components.Shared;

public class EmailForm
{
    [Required(ErrorMessage = "Enter an email address.")]
    public string EmailAddress { get; set; } = string.Empty;
}
