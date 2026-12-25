using System.Security.Claims;
using Disposito.Domain.Constants;
using Disposito.SharedKernel.Constants;
using Microsoft.AspNetCore.Authentication;

namespace Disposito.API.Authorization;

/// <summary>
/// Handles a request with only one of the roles of the user, when it asks for one. An admin acting as
/// a user is therefore treated as any other user, everywhere roles are checked.
/// </summary>
public class ActiveRoleTransformation(IHttpContextAccessor httpContextAccessor)
    : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var activeRole = httpContextAccessor
            .HttpContext?.Request.Headers[Headers.ActiveRole]
            .ToString();

        if (string.IsNullOrEmpty(activeRole))
            return Task.FromResult(principal);

        // Roles are only ever taken away, so asking for one that the user does not have gives nothing.
        foreach (var identity in principal.Identities)
        {
            foreach (var role in identity.FindAll(Claims.Role).ToList())
            {
                if (role.Value != activeRole)
                    identity.RemoveClaim(role);
            }
        }

        return Task.FromResult(principal);
    }
}
