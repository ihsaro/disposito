using Disposito.Contract.Items;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Disposito.API.Routes;

public static class ItemsEndpoints
{
    public static IEndpointRouteBuilder MapItemsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/Items").WithTags("Items");

        group.MapGet("/", ListItems);

        return app;
    }

    private static Task<Ok<List<ItemResponse>>> ListItems(CancellationToken ct) =>
        throw new NotImplementedException();
}
