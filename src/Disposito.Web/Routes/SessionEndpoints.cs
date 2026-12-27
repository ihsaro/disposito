using Disposito.Web.Authentication;
using Disposito.Web.Display;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.Web.Routes;

public static class SessionEndpoints
{
    public static IEndpointRouteBuilder MapSessionEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/role", SwitchRole);

        return app;
    }

    private static async Task<RedirectHttpResult> SwitchRole(
        [FromForm] string role,
        [FromForm] string? returnUrl,
        HttpContext context
    )
    {
        if (await context.SwitchRole(role))
            context.ShowToast(
                role == Roles.Admin ? "You're here as an admin now." : "You're here as a guest now."
            );

        return TypedResults.LocalRedirect(LocalUrl.OrDefault(returnUrl, "/events"));
    }
}
