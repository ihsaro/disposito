using Disposito.Contract.Events;
using Disposito.Domain.Architecture.Result;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.API.Routes;

public static class EventEndpoints
{
    public static IEndpointRouteBuilder MapEventEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/Events")
            .WithTags("Events");

        group.MapPost("/", CreateEventAsync);

        return app;
    }

    private static Task<Created<Result<EventResponse>>> CreateEventAsync([FromBody] UpsertEventRequest request, CancellationToken ct) =>
        throw new NotImplementedException();
}