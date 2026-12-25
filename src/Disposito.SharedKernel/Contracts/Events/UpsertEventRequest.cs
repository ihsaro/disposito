using System.ComponentModel.DataAnnotations;
using Disposito.SharedKernel.Constants;

namespace Disposito.SharedKernel.Contracts.Events;

public class UpsertEventRequest : IValidatableObject
{
    public string? Description { get; set; }
    public DateOnly? EndDate { get; set; }
    public required bool IsPublished { set; get; }
    public required string Name { get; set; }
    public int? PerPersonItemLimit { get; set; }
    public required DateOnly StartDate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Name))
            yield return new ValidationResult(Errors.InvalidEventName, [nameof(Name)]);

        if (EndDate < StartDate)
            yield return new ValidationResult(Errors.InvalidEventDates, [nameof(EndDate)]);

        if (PerPersonItemLimit < 1)
            yield return new ValidationResult(
                Errors.InvalidPerPersonItemLimit,
                [nameof(PerPersonItemLimit)]
            );
    }
}
