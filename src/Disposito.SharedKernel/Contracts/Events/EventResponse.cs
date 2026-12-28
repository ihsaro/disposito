namespace Disposito.SharedKernel.Contracts.Events;

public record EventResponse(
    string? Description,
    DateOnly? EndDate,
    int EventId,
    bool IsPublished,
    string Name,
    int? PerPersonItemLimit,
    int? PerPersonMegabyteLimit,
    DateOnly StartDate
);
