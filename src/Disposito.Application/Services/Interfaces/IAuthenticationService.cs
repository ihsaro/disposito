using Disposito.Domain.Architecture.Result;
using Disposito.SharedKernel.Contracts.Authentication;
using Disposito.SharedKernel.Contracts.Users;

namespace Disposito.Application.Services.Interfaces;

public interface IAuthenticationService
{
    Task<Result<LoginResponse>> ChangePassword(ChangePasswordRequest request, CancellationToken ct);
    Task<Result> ConfirmEmail(ConfirmEmailRequest request, CancellationToken ct);
    Task<Result> ForgotPassword(ForgotPasswordRequest request, CancellationToken ct);
    Task<Result<LoginResponse>> Login(LoginRequest request, CancellationToken ct);
    Task<Result<UserResponse>> Register(RegisterRequest request, CancellationToken ct);
    Task<Result> ResendConfirmation(ResendConfirmationRequest request, CancellationToken ct);
    Task<Result> ResetPassword(ResetPasswordRequest request, CancellationToken ct);
}
