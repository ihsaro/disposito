using Disposito.Application.Mappers;
using Disposito.Application.Services.Interfaces;
using Disposito.Contract.Constants;
using Disposito.Contract.Events;
using Disposito.Domain.Architecture.Persistence.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.Domain.Architecture.Session.Interfaces;
using Disposito.Domain.Architecture.Specification;
using Disposito.Domain.Constants;
using Disposito.Domain.Entities;
using Disposito.Domain.Repositories;

namespace Disposito.Application.Services;

public class EventService(
    IApplicationDbContext db,
    IRepository<Event> eventRepository,
    ISessionAgent session
) : IEventService
{
    public async Task<Result<EventResponse>> CreateEvent(
        UpsertEventRequest request,
        CancellationToken ct
    )
    {
        var @event = request.ToEvent();

        eventRepository.Create(@event);
        await db.CommitAsync(ct);

        return @event.ToEventResponse();
    }

    public async Task<Result> DeleteEvent(int eventId, CancellationToken ct)
    {
        var @event = await eventRepository.GetByIdAsync(eventId, ct);

        if (@event is null)
            return new Error(Errors.EventNotFound, ErrorType.NotFound);

        eventRepository.Delete(@event);
        await db.CommitAsync(ct);

        return new Ok();
    }

    public async Task<Result<EventResponse>> GetEvent(int eventId, CancellationToken ct)
    {
        var canSeeUnpublished = CanSeeUnpublishedEvents();

        var @event = await eventRepository.GetAsync(
            new Specification<Event>
            {
                Criteria = x => x.Id == eventId && (canSeeUnpublished || x.IsPublished),
            },
            ct
        );

        if (@event is null)
            return new Error(Errors.EventNotFound, ErrorType.NotFound);

        return @event.ToEventResponse();
    }

    public async Task<Result<IEnumerable<EventResponse>>> ListEvents(CancellationToken ct)
    {
        var canSeeUnpublished = CanSeeUnpublishedEvents();

        var events = await eventRepository.ListAsync(
            new Specification<Event> { Criteria = x => canSeeUnpublished || x.IsPublished },
            ct
        );

        return events.OrderBy(x => x.StartDate).Select(x => x.ToEventResponse()).ToList();
    }

    public async Task<Result<EventResponse>> UpdateEvent(
        int eventId,
        UpsertEventRequest request,
        CancellationToken ct
    )
    {
        var @event = await eventRepository.GetByIdAsync(eventId, ct);

        if (@event is null)
            return new Error(Errors.EventNotFound, ErrorType.NotFound);

        request.ApplyTo(@event);

        eventRepository.Update(@event);
        await db.CommitAsync(ct);

        return @event.ToEventResponse();
    }

    // Only admins see events that are not published yet.
    private bool CanSeeUnpublishedEvents() => session.IsInRole(Roles.Admin);
}
