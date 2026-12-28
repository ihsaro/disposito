using Disposito.Domain.Architecture.Result;
using Disposito.SharedKernel.Contracts.Items;
using Disposito.SharedKernel.Contracts.Users;

namespace Disposito.Application.Services.Interfaces;

public interface IUserService
{
    Task<Result<UserResponse>> ApproveUser(int userId, CancellationToken ct);
    Task<Result<UserResponse>> CreateAdmin(CreateAdminRequest request, CancellationToken ct);
    Task<Result> DeleteOwnAccount(DeleteOwnAccountRequest request, CancellationToken ct);
    Task<Result> DeleteUser(int userId, CancellationToken ct);
    Task<Result<UserResponse>> GetUser(int userId, CancellationToken ct);
    Task<Result<IEnumerable<ItemResponse>>> ListItems(int userId, CancellationToken ct);
    Task<Result<IEnumerable<UserResponse>>> ListUsers(CancellationToken ct);
    Task<Result<UserResponse>> MakeAdmin(int userId, CancellationToken ct);
    Task<Result<UserResponse>> RevokeAdmin(int userId, CancellationToken ct);
}
