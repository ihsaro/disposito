using System.Net.Mime;
using Disposito.API.Authorization;
using Disposito.Application.Media;
using Disposito.Application.Services.Interfaces;
using Disposito.Contract.Items;
using Disposito.Domain.Architecture.Result;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.API.Routes;

public static class ItemsEndpoints
{
    public static IEndpointRouteBuilder MapItemsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("items").WithTags("Items").RequireAuthorization();

        group.MapPut("{itemId:int}/approval", ApproveItem).RequireAuthorization(Policies.AdminOnly);
        group.MapDelete("{itemId:int}", DeleteItem);
        group.MapGet("{itemId:int}/download", DownloadItem).ProducesMedia();
        group
            .MapDelete("{itemId:int}/approval", RevokeItemApproval)
            .RequireAuthorization(Policies.AdminOnly);
        group.MapGet("{itemId:int}/content", ViewItem).ProducesMedia();

        return app;
    }

    private static async Task<
        Results<Ok<Result<ItemResponse>>, NotFound<Result<ItemResponse>>>
    > ApproveItem(
        [FromRoute] int itemId,
        [FromServices] IItemService itemService,
        CancellationToken ct
    )
    {
        var result = await itemService.ApproveItem(itemId, ct);

        return result switch
        {
            ItemResponse => TypedResults.Ok(result),
            Error => TypedResults.NotFound(result),
        };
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

    private static async Task<Results<FileStreamHttpResult, NotFound<Error>>> DownloadItem(
        [FromRoute] int itemId,
        [FromServices] IItemService itemService,
        CancellationToken ct
    )
    {
        var result = await itemService.GetItemContent(itemId, ct);

        // Naming the file is what makes browsers save it instead of showing it.
        return result switch
        {
            ItemContent item => TypedResults.Stream(
                item.Content,
                item.ContentType,
                item.FileName,
                enableRangeProcessing: true
            ),
            Error error => TypedResults.NotFound(error),
        };
    }

    private static async Task<
        Results<Ok<Result<ItemResponse>>, NotFound<Result<ItemResponse>>>
    > RevokeItemApproval(
        [FromRoute] int itemId,
        [FromServices] IItemService itemService,
        CancellationToken ct
    )
    {
        var result = await itemService.RevokeItemApproval(itemId, ct);

        return result switch
        {
            ItemResponse => TypedResults.Ok(result),
            Error => TypedResults.NotFound(result),
        };
    }

    private static async Task<Results<FileStreamHttpResult, NotFound<Error>>> ViewItem(
        [FromRoute] int itemId,
        [FromServices] IItemService itemService,
        CancellationToken ct
    )
    {
        var result = await itemService.GetItemContent(itemId, ct);

        // Players need ranges to skip through a video without downloading all of it.
        return result switch
        {
            ItemContent item => TypedResults.Stream(
                item.Content,
                item.ContentType,
                enableRangeProcessing: true
            ),
            Error error => TypedResults.NotFound(error),
        };
    }

    // Files are missing from the API docs unless described. Content types with wildcards are not
    // supported there, hence the generic one instead of the picture or video type really sent.
    private static RouteHandlerBuilder ProducesMedia(this RouteHandlerBuilder builder) =>
        builder.Produces<Stream>(StatusCodes.Status200OK, MediaTypeNames.Application.Octet);
}
