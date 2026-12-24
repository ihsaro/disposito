using Disposito.Contract.Items;
using Disposito.Contract.Users;
using Disposito.Domain.Architecture.Result;

namespace Disposito.Application.Services.Interfaces;

public interface IUserService
{
    Task<Result<UserResponse>> CreateAdmin(CreateAdminRequest request, CancellationToken ct);
    Task<Result> DeleteUser(int userId, CancellationToken ct);
    Task<Result<UserResponse>> GetUser(int userId, CancellationToken ct);
    Task<Result<IEnumerable<ItemResponse>>> ListItems(int userId, CancellationToken ct);
    Task<Result<IEnumerable<UserResponse>>> ListUsers(CancellationToken ct);
    Task<Result<UserResponse>> MakeAdmin(int userId, CancellationToken ct);
}
