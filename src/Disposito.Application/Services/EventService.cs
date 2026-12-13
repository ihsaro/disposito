using Disposito.Application.Services.Interfaces;
using Disposito.Contract.Events;
using Disposito.Domain.Architecture.Result;

namespace Disposito.Application.Services;

public class EventService : IEventService
{
    public Task<Result<EventResponse>> CreateEvent(UpsertEventRequest request, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<Result> DeleteEvent(string eventId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<Result<EventResponse>> GetEvent(string eventId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<Result<IEnumerable<EventResponse>>> ListEvents(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<Result<EventResponse>> UpdateEvent(
        string eventId,
        UpsertEventRequest request,
        CancellationToken ct
    )
    {
        throw new NotImplementedException();
    }
}
