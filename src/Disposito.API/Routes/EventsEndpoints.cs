using Disposito.Application.Services.Interfaces;
using Disposito.Contract.Events;
using Disposito.Contract.Items;
using Disposito.Domain.Architecture.Result;
using Disposito.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.API.Routes;

public static class EventsEndpoints
{
    public static IEndpointRouteBuilder MapEventsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/events").WithTags("Events").RequireAuthorization();

        group.MapPost("/", CreateEvent).RequireAuthorization(AdminOnly);
        group.MapDelete("/{eventId:int}", DeleteEvent).RequireAuthorization(AdminOnly);
        group.MapGet("/{eventId:int}", GetEvent);
        group.MapGet("/", ListEvents);
        group.MapGet("/{eventId:int}/items", ListItems);
        group.MapPut("/{eventId:int}", UpdateEvent).RequireAuthorization(AdminOnly);
        group.MapPost("/{eventId:int}/items", UploadItems);

        return app;
    }

    private static void AdminOnly(AuthorizationPolicyBuilder policy) =>
        policy.RequireRole(Roles.Admin);

    private static async Task<
        Results<Created<Result<EventResponse>>, BadRequest<Result<EventResponse>>>
    > CreateEvent(
        [FromBody] UpsertEventRequest request,
        [FromServices] IEventService eventService,
        CancellationToken ct
    )
    {
        var result = await eventService.CreateEvent(request, ct);

        return result switch
        {
            EventResponse @event => TypedResults.Created($"/events/{@event.EventId}", result),
            Error => TypedResults.BadRequest(result),
        };
    }

    private static async Task<Results<Ok<Result>, NotFound<Result>>> DeleteEvent(
        [FromRoute] int eventId,
        [FromServices] IEventService eventService,
        CancellationToken ct
    )
    {
        var result = await eventService.DeleteEvent(eventId, ct);

        // HttpResults.Ok clashes with Result's Ok case, hence the discard.
        return result switch
        {
            Error => TypedResults.NotFound(result),
            _ => TypedResults.Ok(result),
        };
    }

    private static async Task<
        Results<Ok<Result<EventResponse>>, NotFound<Result<EventResponse>>>
    > GetEvent(
        [FromRoute] int eventId,
        [FromServices] IEventService eventService,
        CancellationToken ct
    )
    {
        var result = await eventService.GetEvent(eventId, ct);

        return result switch
        {
            EventResponse => TypedResults.Ok(result),
            Error => TypedResults.NotFound(result),
        };
    }

    private static async Task<Ok<Result<IEnumerable<EventResponse>>>> ListEvents(
        [FromServices] IEventService eventService,
        CancellationToken ct
    ) => TypedResults.Ok(await eventService.ListEvents(ct));

    private static Task<Ok<Result<IEnumerable<ItemResponse>>>> ListItems(
        [FromRoute] int eventId,
        CancellationToken ct
    ) => throw new NotImplementedException();

    private static async Task<
        Results<
            Ok<Result<EventResponse>>,
            BadRequest<Result<EventResponse>>,
            NotFound<Result<EventResponse>>
        >
    > UpdateEvent(
        [FromRoute] int eventId,
        [FromBody] UpsertEventRequest request,
        [FromServices] IEventService eventService,
        CancellationToken ct
    )
    {
        var result = await eventService.UpdateEvent(eventId, request, ct);

        return result switch
        {
            EventResponse => TypedResults.Ok(result),
            Error { Type: ErrorType.NotFound } => TypedResults.NotFound(result),
            Error => TypedResults.BadRequest(result),
        };
    }

    private static Task<Ok<Result>> UploadItems(
        [FromRoute] int eventId,
        [FromForm] IFormFileCollection files,
        CancellationToken ct
    ) => throw new NotImplementedException();
}
