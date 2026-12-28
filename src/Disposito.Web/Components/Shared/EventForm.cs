using System.ComponentModel.DataAnnotations;
using Disposito.SharedKernel.Contracts.Events;

namespace Disposito.Web.Components.Shared;

public class EventForm : IValidatableObject
{
    public string? Description { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsLimitedBySize { get; set; }
    public bool IsPublished { get; set; }

    [Required(ErrorMessage = "Give the event a name.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "The number of shots has to be at least 1.")]
    public int? PerPersonItemLimit { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "The size has to be at least 1 MB.")]
    [RequiredBySize(ErrorMessage = "Choose how much each person can upload.")]
    public int? PerPersonMegabyteLimit { get; set; }

    [Required(ErrorMessage = "Choose the day it starts.")]
    public DateOnly? StartDate { get; set; }

    public static EventForm From(EventResponse @event) =>
        new()
        {
            Description = @event.Description,
            EndDate = @event.EndDate,
            IsLimitedBySize = @event.PerPersonMegabyteLimit is not null,
            IsPublished = @event.IsPublished,
            Name = @event.Name,
            PerPersonItemLimit = @event.PerPersonItemLimit,
            PerPersonMegabyteLimit = @event.PerPersonMegabyteLimit,
            StartDate = @event.StartDate,
        };

    // Only one of the limits applies, so the other one is cleared.
    public UpsertEventRequest ToRequest() =>
        new()
        {
            Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
            EndDate = EndDate,
            IsPublished = IsPublished,
            Name = Name.Trim(),
            PerPersonItemLimit = IsLimitedBySize ? null : PerPersonItemLimit,
            PerPersonMegabyteLimit = IsLimitedBySize ? PerPersonMegabyteLimit : null,
            StartDate = StartDate!.Value,
        };

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate < StartDate)
            yield return new ValidationResult(
                "The event can't end before it starts.",
                [nameof(EndDate)]
            );
    }

    // Being a RequiredAttribute, it is also checked by the browser, which skips fields that are disabled.
    private class RequiredBySizeAttribute : RequiredAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context) =>
            context.ObjectInstance is EventForm { IsLimitedBySize: true }
                ? base.IsValid(value, context)
                : ValidationResult.Success;
    }
}
