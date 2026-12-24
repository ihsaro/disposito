using Disposito.Contract.Constants;
using Disposito.Domain.Architecture.Identity;
using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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

        ThrowIfRoleNotSet(role, await userManager.AddToRoleAsync(user, role));

        await transaction.CommitAsync(ct);

        return user.Id;
    }

    public Task DeleteUser(int userId, CancellationToken ct) =>
        db.Users.Where(x => x.Id == userId).ExecuteDeleteAsync(ct);

    public async Task<Result<UserAccount>> GetUser(int userId, CancellationToken ct)
    {
        var user = await ToUserAccounts(db.Users.Where(x => x.Id == userId))
            .FirstOrDefaultAsync(ct);

        if (user is null)
            return new Error(Errors.UserNotFound, ErrorType.NotFound);

        return user;
    }

    public async Task<IReadOnlyList<UserAccount>> ListUsers(CancellationToken ct) =>
        await ToUserAccounts(db.Users.OrderBy(x => x.Id)).ToListAsync(ct);

    public async Task<Result<UserAccount>> SetRole(int userId, string role, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return new Error(Errors.UserNotFound, ErrorType.NotFound);

        var roles = await userManager.GetRolesAsync(user);

        // Committed together, to avoid leaving the user without a role.
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        ThrowIfRoleNotSet(
            role,
            await userManager.RemoveFromRolesAsync(user, roles.Where(x => x != role))
        );

        if (!roles.Contains(role))
            ThrowIfRoleNotSet(role, await userManager.AddToRoleAsync(user, role));

        await transaction.CommitAsync(ct);

        return new UserAccount(user.Email!, [role], user.Id);
    }

    private static void ThrowIfRoleNotSet(string role, IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"Could not assign role '{role}': "
                    + string.Join(" ", result.Errors.Select(x => x.Description))
            );
    }

    private IQueryable<UserAccount> ToUserAccounts(IQueryable<IdentityUser<int>> users) =>
        users.Select(user => new UserAccount(
            user.Email!,
            db.UserRoles.Where(x => x.UserId == user.Id)
                .Join(db.Roles, x => x.RoleId, x => x.Id, (_, role) => role.Name!)
                .ToList(),
            user.Id
        ));
}
