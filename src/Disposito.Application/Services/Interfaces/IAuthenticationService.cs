using Disposito.Contract.Authentication;
using Disposito.Contract.Users;
using Disposito.Domain.Architecture.Result;

namespace Disposito.Application.Services.Interfaces;

public interface IAuthenticationService
{
    Task<Result<LoginResponse>> Login(LoginRequest request, CancellationToken ct);
    Task<Result<UserResponse>> Register(RegisterRequest request, CancellationToken ct);
}
