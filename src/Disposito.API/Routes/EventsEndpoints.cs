using Disposito.Contract.Events;
using Disposito.Domain.Architecture.Result;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.API.Routes;

public static class EventsEndpoints
{
    public static IEndpointRouteBuilder MapEventsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/Events").WithTags("Events");

        group.MapPost("/", CreateEvent);

        return app;
    }

    private static Task<Created<Result<EventResponse>>> CreateEvent(
        [FromBody] UpsertEventRequest request,
        CancellationToken ct
    ) => throw new NotImplementedException();
}
