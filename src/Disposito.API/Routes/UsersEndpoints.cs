using Disposito.API.Authorization;
using Disposito.Application.Services.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.SharedKernel.Contracts.Items;
using Disposito.SharedKernel.Contracts.Users;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.API.Routes;

public static class UsersEndpoints
{
    public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("users")
            .WithTags("Users")
            .RequireAuthorization(Policies.AdminOnly);

        group.MapPut("{userId:int}/approval", ApproveUser);
        group.MapPost("admins", CreateAdmin);
        group.MapDelete("{userId:int}", DeleteUser);
        group.MapGet("{userId:int}", GetUser);
        group.MapGet("{userId:int}/items", ListItems);
        group.MapGet("", ListUsers);
        group.MapPut("{userId:int}/admin", MakeAdmin);
        group.MapDelete("{userId:int}/admin", RevokeAdmin);

        return app;
    }

    private static async Task<
        Results<Ok<Result<UserResponse>>, JsonHttpResult<Result<UserResponse>>>
    > ApproveUser(
        [FromRoute] int userId,
        [FromServices] IUserService userService,
        CancellationToken ct
    )
    {
        var result = await userService.ApproveUser(userId, ct);

        return result switch
        {
            UserResponse => TypedResults.Ok(result),
            Error error => TypedResults.Json(result, statusCode: (int)error.Type),
        };
    }

    private static async Task<
        Results<Created<Result<UserResponse>>, JsonHttpResult<Result<UserResponse>>>
    > CreateAdmin(
        [FromBody] CreateAdminRequest request,
        [FromServices] IUserService userService,
        CancellationToken ct
    )
    {
        var result = await userService.CreateAdmin(request, ct);

        return result switch
        {
            UserResponse user => TypedResults.Created($"/users/{user.UserId}", result),
            Error error => TypedResults.Json(result, statusCode: (int)error.Type),
        };
    }

    private static async Task<Results<Ok<Result>, BadRequest<Result>, NotFound<Result>>> DeleteUser(
        [FromRoute] int userId,
        [FromServices] IUserService userService,
        CancellationToken ct
    )
    {
        var result = await userService.DeleteUser(userId, ct);

        // HttpResults.Ok clashes with Result's Ok case, hence the discard.
        return result switch
        {
            Error { Type: ErrorType.NotFound } => TypedResults.NotFound(result),
            Error => TypedResults.BadRequest(result),
            _ => TypedResults.Ok(result),
        };
    }

    private static async Task<
        Results<Ok<Result<UserResponse>>, NotFound<Result<UserResponse>>>
    > GetUser([FromRoute] int userId, [FromServices] IUserService userService, CancellationToken ct)
    {
        var result = await userService.GetUser(userId, ct);

        return result switch
        {
            UserResponse => TypedResults.Ok(result),
            Error => TypedResults.NotFound(result),
        };
    }

    private static async Task<
        Results<Ok<Result<IEnumerable<ItemResponse>>>, NotFound<Result<IEnumerable<ItemResponse>>>>
    > ListItems(
        [FromRoute] int userId,
        [FromServices] IUserService userService,
        CancellationToken ct
    )
    {
        var result = await userService.ListItems(userId, ct);

        return result switch
        {
            IEnumerable<ItemResponse> => TypedResults.Ok(result),
            Error => TypedResults.NotFound(result),
        };
    }

    private static async Task<Ok<Result<IEnumerable<UserResponse>>>> ListUsers(
        [FromServices] IUserService userService,
        CancellationToken ct
    ) => TypedResults.Ok(await userService.ListUsers(ct));

    private static async Task<
        Results<
            Ok<Result<UserResponse>>,
            BadRequest<Result<UserResponse>>,
            NotFound<Result<UserResponse>>
        >
    > MakeAdmin(
        [FromRoute] int userId,
        [FromServices] IUserService userService,
        CancellationToken ct
    )
    {
        var result = await userService.MakeAdmin(userId, ct);

        return result switch
        {
            UserResponse => TypedResults.Ok(result),
            Error { Type: ErrorType.NotFound } => TypedResults.NotFound(result),
            Error => TypedResults.BadRequest(result),
        };
    }

    private static async Task<
        Results<
            Ok<Result<UserResponse>>,
            BadRequest<Result<UserResponse>>,
            NotFound<Result<UserResponse>>
        >
    > RevokeAdmin(
        [FromRoute] int userId,
        [FromServices] IUserService userService,
        CancellationToken ct
    )
    {
        var result = await userService.RevokeAdmin(userId, ct);

        return result switch
        {
            UserResponse => TypedResults.Ok(result),
            Error { Type: ErrorType.NotFound } => TypedResults.NotFound(result),
            Error => TypedResults.BadRequest(result),
        };
    }
}
