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

        group.MapPost("/login", Login);
        group.MapPost("/register", Register);

        return app;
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
        Results<Created<Result<UserResponse>>, BadRequest<Result<UserResponse>>>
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
            Error => TypedResults.BadRequest(result),
        };
    }
}
