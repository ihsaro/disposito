using System.Security.Claims;
using Disposito.SharedKernel.Contracts.Items;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Disposito.Web.Authentication;

public static class Session
{
    public const string AccessToken = "access_token";

    // Every role of the user, while RoleClaim only holds the one the user is acting with.
    private const string AssignedRoleClaim = "assigned_role";

    // Access tokens use the same name, but for every role of the user.
    private const string RoleClaim = "role";

    extension(HttpContext context)
    {
        /// <summary>
        /// Logs a user in with an access token of the API, which is kept in the encrypted cookie of
        /// the session so that it never reaches the scripts of the page. Unless told which role to act
        /// with, whoever is an admin starts out acting as one.
        /// </summary>
        public Task StartSession(string accessToken, string? activeRole = null)
        {
            var token = new JsonWebToken(accessToken);
            var roles = token.Claims.Where(x => x.Type == RoleClaim).Select(x => x.Value).ToList();

            var claims = token
                .Claims.Where(x =>
                    x.Type is JwtRegisteredClaimNames.Sub or JwtRegisteredClaimNames.Email
                )
                .Concat(roles.Select(x => new Claim(AssignedRoleClaim, x)));
            activeRole ??= roles.Contains(Roles.Admin) ? Roles.Admin : Roles.User;

            // The session is of no use once the token has expired, hence both ending together.
            var properties = new AuthenticationProperties
            {
                ExpiresUtc = token.ValidTo,
                IsPersistent = true,
            };
            properties.StoreTokens([
                new AuthenticationToken { Name = AccessToken, Value = accessToken },
            ]);

            return context.SignInAsync(CreateUser(claims, activeRole), properties);
        }

        /// <summary>
        /// Makes the user act with another of its roles until the session ends, doing nothing if the
        /// user does not have that role
        /// </summary>
        /// <returns>Boolean if the user now acts with that role or not</returns>
        public async Task<bool> SwitchRole(string role)
        {
            var session = await context.AuthenticateAsync();

            if (session.Principal?.HasClaim(AssignedRoleClaim, role) is not true)
                return false;

            var claims = session.Principal.Claims.Where(x => x.Type != RoleClaim);

            // Keeps the access token, and the session ending along with it.
            await context.SignInAsync(CreateUser(claims, role), session.Properties);

            return true;
        }
    }

    extension(ClaimsPrincipal user)
    {
        public string? ActiveRole => user.FindFirst(RoleClaim)?.Value;

        /// <summary>
        /// Whether the API lets the user delete its own account, which it refuses to admins even while they
        /// act as a guest
        /// </summary>
        public bool CanDeleteAccount => !user.HasClaim(AssignedRoleClaim, Roles.Admin);

        /// <summary>
        /// Whether the user is acting as an admin, which an admin may not be doing right now
        /// </summary>
        public bool IsAdmin => user.IsInRole(Roles.Admin);

        /// <summary>
        /// Role the user has but is not acting with, if any
        /// </summary>
        public string? OtherRole =>
            user.FindAll(AssignedRoleClaim).FirstOrDefault(x => !user.IsInRole(x.Value))?.Value;

        public int UserId =>
            int.TryParse(user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var userId)
                ? userId
                : throw new InvalidOperationException("The user is not logged in.");

        /// <summary>
        /// Whether the API lets the user delete an item, and not only view and download it
        /// </summary>
        public bool CanDelete(ItemResponse item) => user.IsAdmin || item.UploadedBy == user.UserId;
    }

    private static ClaimsPrincipal CreateUser(IEnumerable<Claim> claims, string activeRole) =>
        new(
            new ClaimsIdentity(
                [.. claims, new Claim(RoleClaim, activeRole)],
                CookieAuthenticationDefaults.AuthenticationScheme,
                JwtRegisteredClaimNames.Email,
                RoleClaim
            )
        );
}
