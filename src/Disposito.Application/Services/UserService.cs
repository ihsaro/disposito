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
    IApplicationDbContext db,
    IIdentityAgent identityAgent,
    IRepository<Item> itemRepository,
    ISessionAgent session,
    IStorageAgent storage
) : IUserService
{
    public async Task<Result<UserResponse>> CreateAdmin(
        CreateAdminRequest request,
        CancellationToken ct
    )
    {
        // Admins are users too, so that they can also upload items.
        string[] roles = [Roles.Admin, Roles.User];

        var result = await identityAgent.CreateUser(
            request.EmailAddress,
            request.Password,
            roles,
            ct
        );

        return result switch
        {
            int userId => new UserResponse(request.EmailAddress, roles, userId),
            Error error => error,
        };
    }

    public async Task<Result> DeleteUser(int userId, CancellationToken ct)
    {
        // Admins cannot delete themselves, so that there is always one left.
        if (userId == session.UserId)
            return new Error(Errors.CannotDeleteOwnAccount, ErrorType.BadRequest);

        if (await identityAgent.GetUser(userId, ct) is Error error)
            return error;

        var items = await GetItems(userId, ct);

        // The items are deleted along with the user, hence their files too. These go first and the
        // user goes last, so that a failure leaves the user behind and the deletion can be tried
        // again. For the same reason, it can no longer be cancelled from here.
        foreach (var item in items)
            storage.Delete(item.FileReference);

        itemRepository.Delete(items);
        await db.CommitAsync(CancellationToken.None);

        await identityAgent.DeleteUser(userId, CancellationToken.None);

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
        var result = await identityAgent.AddRole(userId, Roles.Admin, ct);

        return result switch
        {
            UserAccount user => user.ToUserResponse(),
            Error error => error,
        };
    }

    private Task<IEnumerable<Item>> GetItems(int userId, CancellationToken ct) =>
        itemRepository.ListAsync(
            new Specification<Item> { Criteria = x => x.CreatedBy == userId },
            ct
        );
}
