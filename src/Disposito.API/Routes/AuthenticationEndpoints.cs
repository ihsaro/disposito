namespace Disposito.API.Routes;

public static class AuthenticationEndpoints
{
    public static IEndpointRouteBuilder MapAuthenticationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/Authentication").WithTags("Authentication");

        return app;
    }
}
