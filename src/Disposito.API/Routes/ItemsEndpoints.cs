using Disposito.Domain.Architecture.Result;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.API.Routes;

public static class ItemsEndpoints
{
    public static IEndpointRouteBuilder MapItemsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("Items").WithTags("Items");

        group.MapDelete("{itemId:int}", DeleteItem);

        return app;
    }

    private static Task<Ok<Result>> DeleteItem([FromRoute] int itemId, CancellationToken ct) =>
        throw new NotImplementedException();
}
