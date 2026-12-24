using Disposito.Application.Services.Interfaces;
using Disposito.Domain.Architecture.Result;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.API.Routes;

public static class ItemsEndpoints
{
    public static IEndpointRouteBuilder MapItemsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("items").WithTags("Items").RequireAuthorization();

        group.MapDelete("{itemId:int}", DeleteItem);

        return app;
    }

    private static async Task<Results<Ok<Result>, NotFound<Result>>> DeleteItem(
        [FromRoute] int itemId,
        [FromServices] IItemService itemService,
        CancellationToken ct
    )
    {
        var result = await itemService.DeleteItem(itemId, ct);

        // HttpResults.Ok clashes with Result's Ok case, hence the discard.
        return result switch
        {
            Error => TypedResults.NotFound(result),
            _ => TypedResults.Ok(result),
        };
    }
}
