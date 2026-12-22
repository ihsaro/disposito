using Disposito.Application.Services.Interfaces;
using Disposito.Contract.Authentication;
using Disposito.Contract.Users;
using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.Domain.Constants;

namespace Disposito.Application.Services;

internal class AuthenticationService(IIdentityAgent identityAgent) : IAuthenticationService
{
    public async Task<Result<LoginResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await identityAgent.Authenticate(request.EmailAddress, request.Password, ct);

        return result switch
        {
            string accessToken => new LoginResponse(accessToken),
            Error error => error,
        };
    }

    public async Task<Result<UserResponse>> Register(RegisterRequest request, CancellationToken ct)
    {
        var result = await identityAgent.CreateUser(
            request.EmailAddress,
            request.Password,
            Roles.User,
            ct
        );

        return result switch
        {
            int userId => new UserResponse(request.EmailAddress, userId),
            Error error => error,
        };
    }
}
