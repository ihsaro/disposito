using Disposito.Domain.Constants;
using Microsoft.AspNetCore.Authorization;

namespace Disposito.API.Authorization;

public static class Policies
{
    public static readonly AuthorizationPolicy AdminOnly = RequireRole(Roles.Admin);
    public static readonly AuthorizationPolicy UserOnly = RequireRole(Roles.User);

    private static AuthorizationPolicy RequireRole(string role) =>
        new AuthorizationPolicyBuilder().RequireRole(role).Build();
}
