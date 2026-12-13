using Disposito.Contract.Events;
using Disposito.Domain.Architecture.Result;

namespace Disposito.Application.Services.Interfaces;

public interface IEventService
{
    Task<Result<EventResponse>> CreateEvent(UpsertEventRequest request, CancellationToken ct);
    Task<Result> DeleteEvent(string eventId, CancellationToken ct);
    Task<Result<EventResponse>> GetEvent(string eventId, CancellationToken ct);
    Task<Result<IEnumerable<EventResponse>>> ListEvents(CancellationToken ct);
    Task<Result<EventResponse>> UpdateEvent(
        string eventId,
        UpsertEventRequest request,
        CancellationToken ct
    );
}
