using Disposito.Contract.Items;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Disposito.API.Routes;

public static class ItemEndpoints
{
    public static IEndpointRouteBuilder MapItemEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/Items")
            .WithTags("Items");

        group.MapGet("/", ListItemsAsync);

        return app;
    }

    private static Task<Ok<List<ItemResponse>>> ListItemsAsync(CancellationToken ct) =>
        throw new NotImplementedException();
}