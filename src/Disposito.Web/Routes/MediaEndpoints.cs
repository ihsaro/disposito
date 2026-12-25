using Disposito.Web.Api;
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
                Forward(itemId, "content", context, api)
        );
        group.MapGet(
            "/{itemId:int}/download",
            ([FromRoute] int itemId, HttpContext context, [FromServices] ApiClient api) =>
                Forward(itemId, "download", context, api)
        );

        return app;
    }

    private static async Task Forward(int itemId, string action, HttpContext context, ApiClient api)
    {
        var ct = context.RequestAborted;

        using var response = await api.GetItemFile(
            itemId,
            action,
            context.Request.Headers.Range,
            ct
        );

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

        // Files never change, but the next person using the browser may not be allowed to see them.
        context.Response.Headers.CacheControl = "private, max-age=3600";
        context.Response.Headers.Vary = HeaderNames.Cookie;
        // Uploads must never be mistaken for a page, which could act on behalf of whoever opens it.
        context.Response.Headers.XContentTypeOptions = "nosniff";

        await response.Content.CopyToAsync(context.Response.Body, ct);
    }
}
