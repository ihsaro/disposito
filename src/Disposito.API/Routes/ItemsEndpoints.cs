using System.Net.Mime;
using Disposito.API.Authorization;
using Disposito.Application.Media;
using Disposito.Application.Services.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.SharedKernel.Contracts.Items;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.API.Routes;

public static class ItemsEndpoints
{
    public static IEndpointRouteBuilder MapItemsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("items").WithTags("Items").RequireAuthorization();

        group.MapPost("approve", ApproveItems).RequireAuthorization(Policies.AdminOnly);
        group.MapPost("delete", DeleteItems);
        group.MapGet("{itemId:int}/download", DownloadItem).ProducesMedia();
        group.MapPost("download", DownloadItems).ProducesMedia(MediaTypeNames.Application.Zip);
        group
            .MapPost("revoke-approval", RevokeItemApprovals)
            .RequireAuthorization(Policies.AdminOnly);
        group.MapGet("{itemId:int}/content", ViewItem).ProducesMedia();

        return app;
    }

    private static async Task<
        Results<Ok<Result<IEnumerable<ItemResponse>>>, NotFound<Result<IEnumerable<ItemResponse>>>>
    > ApproveItems(
        [FromBody] SelectedItemsRequest request,
        [FromServices] IItemService itemService,
        CancellationToken ct
    )
    {
        var result = await itemService.ApproveItems(request.ItemIds, ct);

        return result switch
        {
            IEnumerable<ItemResponse> => TypedResults.Ok(result),
            Error => TypedResults.NotFound(result),
        };
    }

    private static async Task<
        Results<Ok<Result<IEnumerable<int>>>, NotFound<Result<IEnumerable<int>>>>
    > DeleteItems(
        [FromBody] SelectedItemsRequest request,
        [FromServices] IItemService itemService,
        CancellationToken ct
    )
    {
        var result = await itemService.DeleteItems(request.ItemIds, ct);

        return result switch
        {
            IEnumerable<int> => TypedResults.Ok(result),
            Error => TypedResults.NotFound(result),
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

    private static async Task<Results<PushStreamHttpResult, NotFound<Error>>> DownloadItems(
        [FromBody] SelectedItemsRequest request,
        [FromServices] IItemService itemService,
        CancellationToken ct
    )
    {
        var result = await itemService.GetItemArchive(request.ItemIds, ct);

        return result switch
        {
            ItemArchive archive => TypedResults.Stream(
                stream => archive.WriteTo(stream, ct),
                MediaTypeNames.Application.Zip,
                archive.FileName
            ),
            Error error => TypedResults.NotFound(error),
        };
    }

    private static async Task<
        Results<Ok<Result<IEnumerable<ItemResponse>>>, NotFound<Result<IEnumerable<ItemResponse>>>>
    > RevokeItemApprovals(
        [FromBody] SelectedItemsRequest request,
        [FromServices] IItemService itemService,
        CancellationToken ct
    )
    {
        var result = await itemService.RevokeItemApprovals(request.ItemIds, ct);

        return result switch
        {
            IEnumerable<ItemResponse> => TypedResults.Ok(result),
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
    private static RouteHandlerBuilder ProducesMedia(
        this RouteHandlerBuilder builder,
        string contentType = MediaTypeNames.Application.Octet
    ) => builder.Produces<Stream>(StatusCodes.Status200OK, contentType);
}
