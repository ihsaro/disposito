using Disposito.Contract.Items;
using Disposito.Contract.Users;
using Disposito.Domain.Architecture.Result;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.API.Routes;

public static class UsersEndpoints
{
    public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("users").WithTags("Users");

        group.MapDelete("{userId:int}", DeleteUser);
        group.MapGet("{userId:int}", GetUser);
        group.MapGet("{userId:int}/items", ListItems);
        group.MapGet("", ListUsers);

        return app;
    }

    private static Task<Ok<Result>> DeleteUser([FromRoute] int userId, CancellationToken ct) =>
        throw new NotImplementedException();

    private static Task<Ok<Result<UserResponse>>> GetUser(
        [FromRoute] int userId,
        CancellationToken ct
    ) => throw new NotImplementedException();

    private static Task<Ok<Result<IEnumerable<ItemResponse>>>> ListItems(
        [FromRoute] int userId,
        CancellationToken ct
    ) => throw new NotImplementedException();

    private static Task<Ok<Result<IEnumerable<UserResponse>>>> ListUsers(CancellationToken ct) =>
        throw new NotImplementedException();
}
