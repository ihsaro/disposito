using System.ComponentModel.DataAnnotations;
using Disposito.SharedKernel.Contracts.Events;

namespace Disposito.Web.Components.Shared;

public class EventForm : IValidatableObject
{
    public string? Description { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsPublished { get; set; }

    [Required(ErrorMessage = "Give the event a name.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "The number of shots has to be at least 1.")]
    public int? PerPersonItemLimit { get; set; }

    [Required(ErrorMessage = "Choose the day it starts.")]
    public DateOnly? StartDate { get; set; }

    public static EventForm From(EventResponse @event) =>
        new()
        {
            Description = @event.Description,
            EndDate = @event.EndDate,
            IsPublished = @event.IsPublished,
            Name = @event.Name,
            PerPersonItemLimit = @event.PerPersonItemLimit,
            StartDate = @event.StartDate,
        };

    public UpsertEventRequest ToRequest() =>
        new()
        {
            Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
            EndDate = EndDate,
            IsPublished = IsPublished,
            Name = Name.Trim(),
            PerPersonItemLimit = PerPersonItemLimit,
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
}
