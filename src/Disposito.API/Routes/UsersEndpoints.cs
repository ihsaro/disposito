namespace Disposito.API.Routes;

public static class UsersEndpoints
{
    public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/Users").WithTags("Users");

        return app;
    }
}
