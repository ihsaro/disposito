using System.ComponentModel.DataAnnotations;
using Disposito.Contract.Constants;

namespace Disposito.Contract.Items;

/// <summary>
/// Items to do the same thing to, all at once
/// </summary>
public class SelectedItemsRequest : IValidatableObject
{
    public required IReadOnlyList<int> ItemIds { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Despite being required, it can still be sent as null.
        if (ItemIds is not { Count: > 0 })
            yield return new ValidationResult(Errors.NoItemSelected, [nameof(ItemIds)]);
    }
}
