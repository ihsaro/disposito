using Disposito.Application.Mappers;
using Disposito.Application.Services.Interfaces;
using Disposito.Domain.Architecture.Identity;
using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Architecture.Persistence.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.Domain.Architecture.Session.Interfaces;
using Disposito.Domain.Architecture.Specification;
using Disposito.Domain.Architecture.Storage.Interfaces;
using Disposito.Domain.Constants;
using Disposito.Domain.Entities;
using Disposito.Domain.Repositories;
using Disposito.SharedKernel.Constants;
using Disposito.SharedKernel.Contracts.Items;
using Disposito.SharedKernel.Contracts.Users;

namespace Disposito.Application.Services;

public class UserService(
    IAccountEmailService accountEmailService,
    IApplicationDbContext db,
    IIdentityAgent identityAgent,
    IRepository<Item> itemRepository,
    ISessionAgent session,
    IStorageAgent storage
) : IUserService
{
    public async Task<Result<UserResponse>> ApproveUser(int userId, CancellationToken ct)
    {
        var existing = await identityAgent.GetUser(userId, ct);

        return existing switch
        {
            UserAccount { IsAwaitingApproval: true } user => await ApproveUser(user, ct),
            // Another admin may have just done it, in which case the email is already on its way.
            UserAccount user => user.ToUserResponse(),
            Error error => error,
        };
    }

    public async Task<Result<UserResponse>> CreateAdmin(
        CreateAdminRequest request,
        CancellationToken ct
    )
    {
        // Admins are users too, so that they can also upload items.
        string[] roles = [Roles.Admin, Roles.User];

        var result = await identityAgent.CreateUser(
            request.EmailAddress,
            password: null,
            roles,
            isAwaitingApproval: false,
            ct
        );

        return result switch
        {
            int userId => await SendInvitation(
                new UserResponse(
                    request.EmailAddress,
                    IsAwaitingApproval: false,
                    IsEmailConfirmed: false,
                    roles,
                    userId
                )
            ),
            Error error => error,
        };
    }

    public async Task<Result> DeleteOwnAccount(
        DeleteOwnAccountRequest request,
        CancellationToken ct
    )
    {
        var userId = session.UserId;
        var account = await identityAgent.GetUser(userId, ct);

        if (account is Error notFound)
            return notFound;

        // As in DeleteUser. The session is of no help here, as it leaves out the roles that are not
        // active, so an admin acting as a guest would go through.
        if (account is UserAccount user && user.Roles.Contains(Roles.Admin))
            return new Error(Errors.CannotDeleteOwnAccount, ErrorType.BadRequest);

        if (await identityAgent.CheckPassword(userId, request.CurrentPassword, ct) is Error error)
            return error;

        await DeleteAccount(userId, ct);

        return new Ok();
    }

    public async Task<Result> DeleteUser(int userId, CancellationToken ct)
    {
        // Admins cannot delete themselves, so that there is always one left.
        if (userId == session.UserId)
            return new Error(Errors.CannotDeleteOwnAccount, ErrorType.BadRequest);

        if (await identityAgent.GetUser(userId, ct) is Error error)
            return error;

        await DeleteAccount(userId, ct);

        return new Ok();
    }

    public async Task<Result<UserResponse>> GetUser(int userId, CancellationToken ct)
    {
        var result = await identityAgent.GetUser(userId, ct);

        return result switch
        {
            UserAccount user => user.ToUserResponse(),
            Error error => error,
        };
    }

    public async Task<Result<IEnumerable<ItemResponse>>> ListItems(int userId, CancellationToken ct)
    {
        if (await identityAgent.GetUser(userId, ct) is Error error)
            return error;

        var items = await GetItems(userId, ct);

        return items.OrderBy(x => x.Id).Select(x => x.ToItemResponse()).ToList();
    }

    public async Task<Result<IEnumerable<UserResponse>>> ListUsers(CancellationToken ct)
    {
        var users = await identityAgent.ListUsers(ct);

        return users.Select(x => x.ToUserResponse()).ToList();
    }

    public async Task<Result<UserResponse>> MakeAdmin(int userId, CancellationToken ct)
    {
        var existing = await identityAgent.GetUser(userId, ct);

        if (existing is Error notFound)
            return notFound;

        // Until then, anyone could have signed up with that email.
        if (existing is UserAccount { IsEmailConfirmed: false })
            return new Error(Errors.EmailNotConfirmed, ErrorType.BadRequest);

        var result = await identityAgent.AddRole(userId, Roles.Admin, ct);

        return result switch
        {
            UserAccount user => user.ToUserResponse(),
            Error error => error,
        };
    }

    public async Task<Result<UserResponse>> RevokeAdmin(int userId, CancellationToken ct)
    {
        // As when deleting, so that there is always an admin left.
        if (userId == session.UserId)
            return new Error(Errors.CannotRevokeOwnAdminRights, ErrorType.BadRequest);

        var result = await identityAgent.RemoveRole(userId, Roles.Admin, ct);

        return result switch
        {
            UserAccount user => user.ToUserResponse(),
            Error error => error,
        };
    }

    private async Task<Result<UserResponse>> ApproveUser(UserAccount account, CancellationToken ct)
    {
        // The email goes first, so that the account is still awaiting approval if it can't be sent, for
        // the admin to try again. Once it is sent, the approval can no longer be cancelled.
        var sent = await accountEmailService.SendConfirmation(
            account.EmailAddress,
            account.UserId,
            ct
        );

        if (sent is Error notSent)
            return notSent;

        var result = await identityAgent.ApproveUser(account.UserId, CancellationToken.None);

        return result switch
        {
            UserAccount user => user.ToUserResponse(),
            Error error => error,
        };
    }

    private async Task DeleteAccount(int userId, CancellationToken ct)
    {
        var items = await GetItems(userId, ct);

        // The items are deleted along with the user, hence their files too. These go first and the
        // user goes last, so that a failure leaves the user behind and the deletion can be tried
        // again. For the same reason, it can no longer be cancelled from here.
        foreach (var item in items)
            storage.Delete(item.FileReference);

        itemRepository.Delete(items);
        await db.CommitAsync(CancellationToken.None);

        await identityAgent.DeleteUser(userId, CancellationToken.None);
    }

    private Task<IEnumerable<Item>> GetItems(int userId, CancellationToken ct) =>
        itemRepository.ListAsync(
            new Specification<Item> { Criteria = x => x.CreatedBy == userId },
            ct
        );

    private async Task<Result<UserResponse>> SendInvitation(UserResponse user)
    {
        // Without its email, nobody could use the account and its address would be taken. It is deleted
        // if that fails, for the admin to try again, so none of this can be cancelled.
        var result = await accountEmailService.SendInvitation(
            user.EmailAddress,
            user.UserId,
            CancellationToken.None
        );

        if (result is not Error error)
            return user;

        await identityAgent.DeleteUser(user.UserId, CancellationToken.None);

        return error;
    }
}
