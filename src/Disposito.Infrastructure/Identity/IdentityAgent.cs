using System.Security.Cryptography;
using System.Text;
using Disposito.Domain.Architecture.Identity;
using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.Infrastructure.Persistence;
using Disposito.SharedKernel.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Disposito.Infrastructure.Identity;

public class IdentityAgent(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    : IIdentityAgent
{
    public async Task<Result<UserAccount>> AddRole(int userId, string role, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return new Error(Errors.UserNotFound, ErrorType.NotFound);

        if (!await userManager.IsInRoleAsync(user, role))
            ThrowIfFailed($"add role '{role}'", await userManager.AddToRoleAsync(user, role));

        return await GetUser(userId, ct);
    }

    public async Task<Result<UserAccount>> ApproveUser(int userId, CancellationToken ct)
    {
        // Identity saves every column of a user, such as when counting a wrong password. With a new
        // concurrency stamp, it gives up on doing so if it read the user before the approval, instead
        // of undoing it.
        var concurrencyStamp = Guid.NewGuid().ToString();

        await db
            .Users.Where(x => x.Id == userId)
            .ExecuteUpdateAsync(
                x =>
                    x.SetProperty(user => user.ConcurrencyStamp, concurrencyStamp)
                        .SetProperty(user => user.IsAwaitingApproval, false),
                ct
            );

        return await GetUser(userId, ct);
    }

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

        // Both are only told to those who know the password, as they reveal that the account exists.
        if (user.IsAwaitingApproval)
            return new Error(Errors.AccountNotApproved, ErrorType.Unauthorized);

        if (!user.EmailConfirmed)
            return new Error(Errors.EmailNotConfirmed, ErrorType.Forbidden);

        return await ToAuthenticatedUser(user);
    }

    public async Task<Result<AuthenticatedUser>> ChangePassword(
        int userId,
        string currentPassword,
        string newPassword,
        CancellationToken ct
    )
    {
        var user = await GetIdentityUser(userId);

        if (await userManager.IsLockedOutAsync(user))
            return new Error(Errors.AccountLockedOut, ErrorType.BadRequest);

        var changed = await userManager.ChangePasswordAsync(user, currentPassword, newPassword);

        if (HasError(changed, nameof(IdentityErrorDescriber.PasswordMismatch)))
        {
            // Counts towards the same lockout as logging in, so that the password cannot be guessed here.
            await userManager.AccessFailedAsync(user);
            return new Error(Errors.InvalidCurrentPassword, ErrorType.BadRequest);
        }

        if (!changed.Succeeded)
            return ToError(changed);

        await userManager.ResetAccessFailedCountAsync(user);

        return await ToAuthenticatedUser(user);
    }

    public async Task<Result> CheckPassword(int userId, string password, CancellationToken ct)
    {
        var user = await GetIdentityUser(userId);

        if (await userManager.IsLockedOutAsync(user))
            return new Error(Errors.AccountLockedOut, ErrorType.BadRequest);

        if (!await userManager.CheckPasswordAsync(user, password))
        {
            // Counts towards the same lockout as logging in, so that the password cannot be guessed here.
            await userManager.AccessFailedAsync(user);
            return new Error(Errors.InvalidCurrentPassword, ErrorType.BadRequest);
        }

        await userManager.ResetAccessFailedCountAsync(user);

        return new Ok();
    }

    public async Task<Result> ConfirmEmail(int userId, string token, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null || !(await userManager.ConfirmEmailAsync(user, token)).Succeeded)
            return new Error(Errors.InvalidLink, ErrorType.BadRequest);

        return new Ok();
    }

    public async Task<string> CreateEmailConfirmationToken(int userId, CancellationToken ct) =>
        await userManager.GenerateEmailConfirmationTokenAsync(await GetIdentityUser(userId));

    public async Task<string> CreatePasswordResetToken(int userId, CancellationToken ct) =>
        await userManager.GeneratePasswordResetTokenAsync(await GetIdentityUser(userId));

    public async Task<Result<int>> CreateUser(
        string emailAddress,
        string? password,
        IReadOnlyList<string> roles,
        bool isAwaitingApproval,
        CancellationToken ct
    )
    {
        var user = new ApplicationUser
        {
            Email = emailAddress,
            IsAwaitingApproval = isAwaitingApproval,
            UserName = emailAddress,
        };

        // UserManager saves after each call, so the user and its roles are committed together
        // to avoid leaving a user without any role behind.
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var created = password is null
            ? await userManager.CreateAsync(user)
            : await userManager.CreateAsync(user, password);

        if (!created.Succeeded)
            return ToError(created);

        ThrowIfFailed(
            $"add roles '{string.Join(", ", roles)}'",
            await userManager.AddToRolesAsync(user, roles)
        );

        await transaction.CommitAsync(ct);

        return user.Id;
    }

    public Task DeleteUser(int userId, CancellationToken ct) =>
        db.Users.Where(x => x.Id == userId).ExecuteDeleteAsync(ct);

    public Task<UserAccount?> FindUser(string emailAddress, CancellationToken ct)
    {
        var normalizedEmail = userManager.NormalizeEmail(emailAddress);

        return ToUserAccounts(db.Users.Where(x => x.NormalizedEmail == normalizedEmail))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Result<UserAccount>> GetUser(int userId, CancellationToken ct)
    {
        var user = await ToUserAccounts(db.Users.Where(x => x.Id == userId))
            .FirstOrDefaultAsync(ct);

        if (user is null)
            return new Error(Errors.UserNotFound, ErrorType.NotFound);

        return user;
    }

    public async Task<bool> IsSessionValid(int userId, string sessionStamp, CancellationToken ct)
    {
        var securityStamp = await db
            .Users.Where(x => x.Id == userId)
            .Select(x => x.SecurityStamp)
            .FirstOrDefaultAsync(ct);

        return securityStamp is not null && ToSessionStamp(securityStamp) == sessionStamp;
    }

    public async Task<IReadOnlyList<UserAccount>> ListUsers(CancellationToken ct) =>
        await ToUserAccounts(db.Users.OrderBy(x => x.Id)).ToListAsync(ct);

    public async Task<Result<UserAccount>> RemoveRole(int userId, string role, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return new Error(Errors.UserNotFound, ErrorType.NotFound);

        if (await userManager.IsInRoleAsync(user, role))
        {
            // Access tokens hold the roles, so the role would live on in the ones already issued. Both
            // are committed together, for it not to be gone here while still working there.
            await using var transaction = await db.Database.BeginTransactionAsync(ct);

            ThrowIfFailed(
                $"remove role '{role}'",
                await userManager.RemoveFromRoleAsync(user, role)
            );
            ThrowIfFailed("end the sessions", await userManager.UpdateSecurityStampAsync(user));

            await transaction.CommitAsync(ct);
        }

        return await GetUser(userId, ct);
    }

    public async Task<Result> ResetPassword(
        int userId,
        string token,
        string newPassword,
        CancellationToken ct
    )
    {
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return new Error(Errors.InvalidLink, ErrorType.BadRequest);

        // The token only works once, so everything is committed together.
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var reset = await userManager.ResetPasswordAsync(user, token, newPassword);

        if (HasError(reset, nameof(IdentityErrorDescriber.InvalidToken)))
            return new Error(Errors.InvalidLink, ErrorType.BadRequest);

        if (!reset.Succeeded)
            return ToError(reset);

        user.AccessFailedCount = 0;
        user.EmailConfirmed = true;
        user.LockoutEnd = null;
        ThrowIfFailed("confirm the email", await userManager.UpdateAsync(user));

        await transaction.CommitAsync(ct);

        return new Ok();
    }

    private static bool HasError(IdentityResult result, string code) =>
        result.Errors.Any(x => x.Code == code);

    private static void ThrowIfFailed(string action, IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"Could not {action}: " + string.Join(" ", result.Errors.Select(x => x.Description))
            );
    }

    private static Error ToError(IdentityResult result) =>
        new(result.Errors.Select(x => x.Description), ErrorType.BadRequest);

    // Identity renews the security stamp whenever the password changes, and RemoveRole does it too. It
    // is meant to stay secret, while anyone can read what a token holds, hence only its hash being
    // handed out.
    private static string ToSessionStamp(string securityStamp) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(securityStamp)));

    private async Task<ApplicationUser> GetIdentityUser(int userId) =>
        await userManager.FindByIdAsync(userId.ToString())
        ?? throw new InvalidOperationException($"User {userId} does not exist.");

    private async Task<AuthenticatedUser> ToAuthenticatedUser(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var securityStamp = await userManager.GetSecurityStampAsync(user);

        return new AuthenticatedUser(
            user.Email!,
            [.. roles],
            ToSessionStamp(securityStamp),
            user.Id
        );
    }

    private IQueryable<UserAccount> ToUserAccounts(IQueryable<ApplicationUser> users) =>
        users.Select(user => new UserAccount(
            user.Email!,
            user.IsAwaitingApproval,
            user.EmailConfirmed,
            db.UserRoles.Where(x => x.UserId == user.Id)
                .Join(db.Roles, x => x.RoleId, x => x.Id, (_, role) => role.Name!)
                .ToList(),
            user.Id
        ));
}
