using Disposito.Web.Api;
using Disposito.Web.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;

namespace Disposito.Web;

public static class WebDependencyResolver
{
    public static IServiceCollection RegisterWebDependencies(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        // Pages are only rendered on the server, hence no interactive render mode being added.
        services.AddRazorComponents();

        services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.AccessDeniedPath = "/access-denied";
                options.Cookie.Name = "disposito";
                options.LoginPath = "/login";
                options.ReturnUrlParameter = "returnUrl";
                options.SlidingExpiration = false;
            });
        services.AddAuthorization();
        services.AddCascadingAuthenticationState();

        services.Configure<ApiOptions>(configuration.GetSection(ApiOptions.Section));
        services.AddHttpContextAccessor();
        services.AddTransient<AccessTokenHandler>();
        services
            .AddHttpClient<ApiClient>(
                (provider, http) =>
                    http.BaseAddress = new Uri(
                        provider.GetRequiredService<IOptions<ApiOptions>>().Value.BaseUrl
                    )
            )
            .AddHttpMessageHandler<AccessTokenHandler>();

        return services;
    }
}
