using Disposito.Web.Api;
using Disposito.Web.Display;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace Disposito.Web.Routes;

/// <summary>
/// Hands the files of the API over to the browser, which cannot send an access token for them itself
/// </summary>
public static class MediaEndpoints
{
    // Everything the browser needs for showing or saving a file, and for skipping through a video.
    private static readonly string[] ForwardedHeaders =
    [
        HeaderNames.AcceptRanges,
        HeaderNames.ContentDisposition,
        HeaderNames.ContentLength,
        HeaderNames.ContentRange,
        HeaderNames.ContentType,
    ];

    public static IEndpointRouteBuilder MapMediaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/media").RequireAuthorization();

        group.MapGet(
            "/{itemId:int}",
            ([FromRoute] int itemId, HttpContext context, [FromServices] ApiClient api) =>
                ForwardItem(itemId, "content", context, api)
        );
        group.MapGet(
            "/{itemId:int}/download",
            ([FromRoute] int itemId, HttpContext context, [FromServices] ApiClient api) =>
                ForwardItem(itemId, "download", context, api)
        );
        group.MapPost("/download", DownloadItems);
        group.MapGet("/download", LeaveDownload);

        return app;
    }

    private static async Task DownloadItems(
        [FromForm] string? itemIds,
        HttpContext context,
        [FromServices] ApiClient api
    )
    {
        using var response = await api.GetItemArchive(
            ItemIds.Read(itemIds),
            context.RequestAborted
        );

        if (response.IsSuccessStatusCode)
            context.ShowToast("Your download has started.");

        await Forward(response, context);
    }

    private static async Task Forward(HttpResponseMessage response, HttpContext context)
    {
        context.Response.StatusCode = (int)response.StatusCode;

        if (!response.IsSuccessStatusCode)
            return;

        foreach (var name in ForwardedHeaders)
        {
            if (
                response.Headers.TryGetValues(name, out var values)
                || response.Content.Headers.TryGetValues(name, out values)
            )
                context.Response.Headers[name] = values.ToArray();
        }

        // Uploads must never be mistaken for a page, which could act on behalf of whoever opens it.
        context.Response.Headers.XContentTypeOptions = "nosniff";

        await response.Content.CopyToAsync(context.Response.Body, context.RequestAborted);
    }

    private static async Task ForwardItem(
        int itemId,
        string action,
        HttpContext context,
        ApiClient api
    )
    {
        using var response = await api.GetItemFile(
            itemId,
            action,
            context.Request.Headers.Range,
            context.RequestAborted
        );

        if (response.IsSuccessStatusCode)
        {
            // Files never change, but the next person using the browser may not be allowed to see them.
            context.Response.Headers.CacheControl = "private, max-age=3600";
            context.Response.Headers.Vary = HeaderNames.Cookie;
        }

        await Forward(response, context);
    }

    // Only reached by logging in again after the session ended, once the selection is lost. Goes
    // back to where the items can be selected.
    private static RedirectHttpResult LeaveDownload([FromQuery] string? returnUrl) =>
        TypedResults.LocalRedirect(LocalUrl.OrDefault(returnUrl, "/events"));
}
