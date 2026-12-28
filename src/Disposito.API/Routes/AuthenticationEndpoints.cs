using Disposito.Application.Services.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.SharedKernel.Contracts.Authentication;
using Disposito.SharedKernel.Contracts.Users;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.API.Routes;

public static class AuthenticationEndpoints
{
    public static IEndpointRouteBuilder MapAuthenticationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/authentication").WithTags("Authentication");

        group.MapPost("/change-password", ChangePassword).RequireAuthorization();
        group.MapPost("/confirm-email", ConfirmEmail);
        group.MapPost("/delete-account", DeleteOwnAccount).RequireAuthorization();
        group.MapPost("/forgot-password", ForgotPassword);
        group.MapPost("/login", Login);
        group.MapPost("/register", Register);
        group.MapPost("/resend-confirmation", ResendConfirmation);
        group.MapPost("/reset-password", ResetPassword);

        return app;
    }

    private static async Task<
        Results<Ok<Result<LoginResponse>>, BadRequest<Result<LoginResponse>>>
    > ChangePassword(
        [FromBody] ChangePasswordRequest request,
        [FromServices] IAuthenticationService authenticationService,
        CancellationToken ct
    )
    {
        var result = await authenticationService.ChangePassword(request, ct);

        return result switch
        {
            LoginResponse => TypedResults.Ok(result),
            Error => TypedResults.BadRequest(result),
        };
    }

    private static async Task<Results<Ok<Result>, BadRequest<Result>>> ConfirmEmail(
        [FromBody] ConfirmEmailRequest request,
        [FromServices] IAuthenticationService authenticationService,
        CancellationToken ct
    )
    {
        var result = await authenticationService.ConfirmEmail(request, ct);

        // HttpResults.Ok clashes with Result's Ok case, hence the discard.
        return result switch
        {
            Error => TypedResults.BadRequest(result),
            _ => TypedResults.Ok(result),
        };
    }

    private static async Task<
        Results<Ok<Result>, BadRequest<Result>, NotFound<Result>>
    > DeleteOwnAccount(
        [FromBody] DeleteOwnAccountRequest request,
        [FromServices] IUserService userService,
        CancellationToken ct
    )
    {
        var result = await userService.DeleteOwnAccount(request, ct);

        return result switch
        {
            Error { Type: ErrorType.NotFound } => TypedResults.NotFound(result),
            Error => TypedResults.BadRequest(result),
            _ => TypedResults.Ok(result),
        };
    }

    private static async Task<Results<Ok<Result>, JsonHttpResult<Result>>> ForgotPassword(
        [FromBody] ForgotPasswordRequest request,
        [FromServices] IAuthenticationService authenticationService,
        CancellationToken ct
    )
    {
        var result = await authenticationService.ForgotPassword(request, ct);

        return result switch
        {
            Error error => TypedResults.Json(result, statusCode: (int)error.Type),
            _ => TypedResults.Ok(result),
        };
    }

    private static async Task<
        Results<Ok<Result<LoginResponse>>, JsonHttpResult<Result<LoginResponse>>>
    > Login(
        [FromBody] LoginRequest request,
        [FromServices] IAuthenticationService authenticationService,
        CancellationToken ct
    )
    {
        var result = await authenticationService.Login(request, ct);

        return result switch
        {
            LoginResponse => TypedResults.Ok(result),
            Error error => TypedResults.Json(result, statusCode: (int)error.Type),
        };
    }

    private static async Task<
        Results<Created<Result<UserResponse>>, JsonHttpResult<Result<UserResponse>>>
    > Register(
        [FromBody] RegisterRequest request,
        [FromServices] IAuthenticationService authenticationService,
        CancellationToken ct
    )
    {
        var result = await authenticationService.Register(request, ct);

        return result switch
        {
            UserResponse user => TypedResults.Created($"/users/{user.UserId}", result),
            Error error => TypedResults.Json(result, statusCode: (int)error.Type),
        };
    }

    private static async Task<Results<Ok<Result>, JsonHttpResult<Result>>> ResendConfirmation(
        [FromBody] ResendConfirmationRequest request,
        [FromServices] IAuthenticationService authenticationService,
        CancellationToken ct
    )
    {
        var result = await authenticationService.ResendConfirmation(request, ct);

        return result switch
        {
            Error error => TypedResults.Json(result, statusCode: (int)error.Type),
            _ => TypedResults.Ok(result),
        };
    }

    private static async Task<Results<Ok<Result>, BadRequest<Result>>> ResetPassword(
        [FromBody] ResetPasswordRequest request,
        [FromServices] IAuthenticationService authenticationService,
        CancellationToken ct
    )
    {
        var result = await authenticationService.ResetPassword(request, ct);

        return result switch
        {
            Error => TypedResults.BadRequest(result),
            _ => TypedResults.Ok(result),
        };
    }
}
