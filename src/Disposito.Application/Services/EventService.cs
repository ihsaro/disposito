using Disposito.Application.Services.Interfaces;
using Disposito.Contract.Events;
using Disposito.Domain.Architecture.Persistence.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.Domain.Architecture.Session.Interfaces;
using Disposito.Domain.Entities;
using Disposito.Domain.Repositories;

namespace Disposito.Application.Services;

public class EventService(
    IApplicationDbContext db,
    IRepository<Event> eventRepository,
    ISessionAgent session
) : IEventService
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
