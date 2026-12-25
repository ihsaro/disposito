using Disposito.Domain.Architecture.Result;
using Disposito.SharedKernel.Contracts.Events;

namespace Disposito.Application.Services.Interfaces;

public interface IEventService
{
    Task<Result<EventResponse>> CreateEvent(UpsertEventRequest request, CancellationToken ct);
    Task<Result> DeleteEvent(int eventId, CancellationToken ct);
    Task<Result<EventResponse>> GetEvent(int eventId, CancellationToken ct);
    Task<Result<IEnumerable<EventResponse>>> ListEvents(CancellationToken ct);
    Task<Result<EventResponse>> UpdateEvent(
        int eventId,
        UpsertEventRequest request,
        CancellationToken ct
    );
}
