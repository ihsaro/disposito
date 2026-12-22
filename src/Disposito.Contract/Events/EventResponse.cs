namespace Disposito.Contract.Events;

public record EventResponse(
    string? Description,
    DateOnly? EndDate,
    int EventId,
    bool IsPublished,
    string Name,
    int? PerPersonItemLimit,
    DateOnly StartDate
);
