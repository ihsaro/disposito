using Disposito.Contract.Events;
using Disposito.Contract.Items;
using Disposito.Domain.Architecture.Result;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.API.Routes;

public static class EventsEndpoints
{
    public static IEndpointRouteBuilder MapEventsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/events").WithTags("Events");

        group.MapPost("/", CreateEvent);
        group.MapDelete("/{eventId:int}", DeleteEvent);
        group.MapGet("/{eventId:int}", GetEvent);
        group.MapGet("/", ListEvents);
        group.MapGet("/{eventId:int}/items", ListItems);
        group.MapPut("/{eventId:int}", UpdateEvent);
        group.MapPost("/{eventId:int}/items", UploadItems);

        return app;
    }

    private static Task<Created<Result<EventResponse>>> CreateEvent(
        [FromBody] UpsertEventRequest request,
        CancellationToken ct
    ) => throw new NotImplementedException();

    private static Task<Ok<Result>> DeleteEvent([FromRoute] int eventId, CancellationToken ct) =>
        throw new NotImplementedException();

    private static Task<Ok<Result<EventResponse>>> GetEvent(
        [FromRoute] int eventId,
        CancellationToken ct
    ) => throw new NotImplementedException();

    private static Task<Ok<Result<IEnumerable<EventResponse>>>> ListEvents(CancellationToken ct) =>
        throw new NotImplementedException();

    private static Task<Ok<Result<IEnumerable<ItemResponse>>>> ListItems(
        [FromRoute] int eventId,
        CancellationToken ct
    ) => throw new NotImplementedException();

    private static Task<Ok<Result<EventResponse>>> UpdateEvent(
        [FromRoute] int eventId,
        [FromBody] UpsertEventRequest request,
        CancellationToken ct
    ) => throw new NotImplementedException();

    private static Task<Ok<Result>> UploadItems(
        [FromRoute] int eventId,
        [FromForm] IFormFileCollection files,
        CancellationToken ct
    ) => throw new NotImplementedException();
}
