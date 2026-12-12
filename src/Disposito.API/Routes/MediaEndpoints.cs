using Disposito.Contract.Media;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Disposito.API.Routes;

public static class MediaEndpoints
{
    public static IEndpointRouteBuilder MapMediaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/media")
            .WithTags("Media");

        group.MapGet("/", ListMediaAsync);

        return app;
    }

    private static Task<Ok<List<MediaResponse>>> ListMediaAsync(CancellationToken ct) =>
        throw new NotImplementedException();
}