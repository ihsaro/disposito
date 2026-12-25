using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Disposito.Web.Display;

public static class LocalUrl
{
    extension(HttpContext context)
    {
        /// <summary>
        /// Address shown by the browser, even while an error page is answered in place of the one asked
        /// </summary>
        public string CurrentUrl =>
            context.Features.Get<IStatusCodeReExecuteFeature>() is { } original
                ? new PathString(original.OriginalPath) + original.OriginalQueryString
                : context.Request.Path + context.Request.QueryString;
    }

    /// <summary>
    /// Keeps an address coming from a link only if it stays on this site, so that nobody can be sent
    /// to another one after logging in
    /// </summary>
    public static string OrDefault(string? url, string defaultUrl) =>
        RedirectHttpResult.IsLocalUrl(url) ? url : defaultUrl;
}
