using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Constants;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Disposito.API.Session;

public static class SessionValidator
{
    /// <summary>
    /// Refuses an access token that has not expired yet, but whose user has changed its password, lost a
    /// role or was deleted since it was issued
    /// </summary>
    public static async Task Validate(TokenValidatedContext context)
    {
        var identityAgent =
            context.HttpContext.RequestServices.GetRequiredService<IIdentityAgent>();

        var isValid =
            int.TryParse(
                context.Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value,
                out var userId
            )
            && context.Principal?.FindFirst(Claims.SessionStamp)?.Value is { } sessionStamp
            && await identityAgent.IsSessionValid(
                userId,
                sessionStamp,
                context.HttpContext.RequestAborted
            );

        if (!isValid)
            context.Fail("The session has ended.");
    }
}
