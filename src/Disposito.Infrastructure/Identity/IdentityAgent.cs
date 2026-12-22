using Disposito.Contract.Constants;
using Disposito.Domain.Architecture.Identity;
using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;

namespace Disposito.Infrastructure.Identity;

public class IdentityAgent(ApplicationDbContext db, UserManager<IdentityUser<int>> userManager)
    : IIdentityAgent
{
    public async Task<Result<AuthenticatedUser>> Authenticate(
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

        return new AuthenticatedUser(user.Email ?? emailAddress, [.. roles], user.Id);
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
}
