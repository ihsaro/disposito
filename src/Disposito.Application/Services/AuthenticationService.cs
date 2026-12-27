using Disposito.Application.Services.Interfaces;
using Disposito.Domain.Architecture.Email.Interfaces;
using Disposito.Domain.Architecture.Identity;
using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.Domain.Architecture.Session.Interfaces;
using Disposito.Domain.Constants;
using Disposito.SharedKernel.Constants;
using Disposito.SharedKernel.Contracts.Authentication;
using Disposito.SharedKernel.Contracts.Users;

namespace Disposito.Application.Services;

internal class AuthenticationService(
    IAccountEmailService accountEmailService,
    IEmailAgent emailAgent,
    IIdentityAgent identityAgent,
    ISessionAgent session,
    ITokenAgent tokenAgent
) : IAuthenticationService
{
    public async Task<Result<LoginResponse>> ChangePassword(
        ChangePasswordRequest request,
        CancellationToken ct
    )
    {
        var result = await identityAgent.ChangePassword(
            session.UserId,
            request.CurrentPassword,
            request.NewPassword,
            ct
        );

        // Ends the session making the request too, hence the new token for it to go on.
        return ToLoginResponse(result);
    }

    public Task<Result> ConfirmEmail(ConfirmEmailRequest request, CancellationToken ct) =>
        identityAgent.ConfirmEmail(request.UserId, request.Token, ct);

    public async Task<Result> ForgotPassword(ForgotPasswordRequest request, CancellationToken ct)
    {
        // Comes before looking for the account, as the answers must not tell whether there is one.
        if (!emailAgent.TryReserve(request.EmailAddress))
            return new Error(Errors.EmailSentRecently, ErrorType.TooManyRequests);

        if (await identityAgent.FindUser(request.EmailAddress, ct) is not { } user)
            return new Ok();

        return await accountEmailService.SendPasswordReset(user.EmailAddress, user.UserId, ct);
    }

    public async Task<Result<LoginResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await identityAgent.Authenticate(request.EmailAddress, request.Password, ct);

        return ToLoginResponse(result);
    }

    public async Task<Result<UserResponse>> Register(RegisterRequest request, CancellationToken ct)
    {
        string[] roles = [Roles.User];

        var result = await identityAgent.CreateUser(
            request.EmailAddress,
            request.Password,
            roles,
            ct
        );

        return result switch
        {
            int userId => await SendConfirmation(
                new UserResponse(request.EmailAddress, IsEmailConfirmed: false, roles, userId)
            ),
            Error error => error,
        };
    }

    public async Task<Result> ResendConfirmation(
        ResendConfirmationRequest request,
        CancellationToken ct
    )
    {
        // Comes before looking for the account, as the answers must not tell whether there is one.
        if (!emailAgent.TryReserve(request.EmailAddress))
            return new Error(Errors.EmailSentRecently, ErrorType.TooManyRequests);

        if (
            await identityAgent.FindUser(request.EmailAddress, ct)
            is not { IsEmailConfirmed: false } user
        )
            return new Ok();

        return await accountEmailService.SendConfirmation(user.EmailAddress, user.UserId, ct);
    }

    public Task<Result> ResetPassword(ResetPasswordRequest request, CancellationToken ct) =>
        identityAgent.ResetPassword(request.UserId, request.Token, request.NewPassword, ct);

    private async Task<Result<UserResponse>> SendConfirmation(UserResponse user)
    {
        // Without its email, the account could not be used and its address would be taken. It is deleted
        // if that fails, for the user to sign up again, so none of this can be cancelled.
        var result = await accountEmailService.SendConfirmation(
            user.EmailAddress,
            user.UserId,
            CancellationToken.None
        );

        if (result is not Error error)
            return user;

        await identityAgent.DeleteUser(user.UserId, CancellationToken.None);

        return error;
    }

    private Result<LoginResponse> ToLoginResponse(Result<AuthenticatedUser> result) =>
        result switch
        {
            AuthenticatedUser user => new LoginResponse(tokenAgent.CreateAccessToken(user)),
            Error error => error,
        };
}
