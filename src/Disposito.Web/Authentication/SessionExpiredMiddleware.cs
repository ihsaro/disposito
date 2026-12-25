using Microsoft.AspNetCore.Authentication;

namespace Disposito.Web.Authentication;

/// <summary>
/// Sends users back to the login page once the API no longer accepts their access token
/// </summary>
public class SessionExpiredMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (SessionExpiredException) when (!context.Response.HasStarted)
        {
            var returnUrl = context.Request.Path + context.Request.QueryString;

            await context.SignOutAsync();
            context.Response.Redirect($"/login?returnUrl={Uri.EscapeDataString(returnUrl)}");
        }
    }
}
