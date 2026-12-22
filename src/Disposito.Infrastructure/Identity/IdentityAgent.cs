using System.Security.Claims;
using System.Text;
using Disposito.Domain.Architecture.Identity;
using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.Domain.Constants;
using Disposito.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Disposito.Infrastructure.Identity;

public class IdentityAgent(
    ApplicationDbContext db,
    IOptions<JwtOptions> jwtOptions,
    UserManager<IdentityUser<int>> userManager
) : IIdentityAgent
{
    private const string RoleClaim = "role";

    public async Task<Result<string>> Authenticate(
        string emailAddress,
        string password,
        CancellationToken ct
    )
    {
        var user = await userManager.FindByEmailAsync(emailAddress);

        if (user is null)
            return new Error(Errors.InvalidCredentials, ErrorType.Unauthorized);

        if (await userManager.IsLockedOutAsync(user))
            return new Error(Errors.AccountLockedOut, ErrorType.Unauthorized);

        if (!await userManager.CheckPasswordAsync(user, password))
        {
            // Counts towards a lockout, as configured in IdentityOptions.Lockout.
            await userManager.AccessFailedAsync(user);
            return new Error(Errors.InvalidCredentials, ErrorType.Unauthorized);
        }

        await userManager.ResetAccessFailedCountAsync(user);

        var roles = await userManager.GetRolesAsync(user);

        return CreateAccessToken(user, roles);
    }

    public async Task<Result<int>> CreateUser(
        string emailAddress,
        string password,
        string role,
        CancellationToken ct
    )
    {
        var user = new IdentityUser<int> { Email = emailAddress, UserName = emailAddress };

        // UserManager saves after each call, so the user and its role are committed together
        // to avoid leaving a user without a role behind.
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var created = await userManager.CreateAsync(user, password);

        if (!created.Succeeded)
            return new Error(created.Errors.Select(x => x.Description), ErrorType.BadRequest);

        var roleAssigned = await userManager.AddToRoleAsync(user, role);

        if (!roleAssigned.Succeeded)
            throw new InvalidOperationException(
                $"Could not assign role '{role}': "
                    + string.Join(" ", roleAssigned.Errors.Select(x => x.Description))
            );

        await transaction.CommitAsync(ct);

        return user.Id;
    }

    private string CreateAccessToken(IdentityUser<int> user, IEnumerable<string> roles)
    {
        var options = jwtOptions.Value;

        // One claim per role, which the token holds as an array when the user has several.
        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            .. roles.Select(role => new Claim(RoleClaim, role)),
        ];

        var descriptor = new SecurityTokenDescriptor
        {
            Audience = options.Audience,
            Expires = DateTime.UtcNow.Add(options.AccessTokenLifetime),
            Issuer = options.Issuer,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey)),
                SecurityAlgorithms.HmacSha256
            ),
            Subject = new ClaimsIdentity(claims),
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
