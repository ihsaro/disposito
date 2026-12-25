using System.Security.Claims;
using Disposito.Domain.Architecture.Session.Interfaces;
using Disposito.SharedKernel.Constants;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Disposito.API.Session;

public class SessionAgent(IHttpContextAccessor httpContextAccessor) : ISessionAgent
{
    public int UserId =>
        int.TryParse(User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var userId)
            ? userId
            : throw new InvalidOperationException(Errors.NoAuthenticatedUser);

    public bool IsInRole(string role) => User.IsInRole(role);

    private ClaimsPrincipal User =>
        httpContextAccessor.HttpContext?.User
        ?? throw new InvalidOperationException(Errors.NoRequestInProgress);
}
