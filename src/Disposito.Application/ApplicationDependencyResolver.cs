using Disposito.Application.Services;
using Disposito.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Disposito.Application;

public static class ApplicationDependencyResolver
{
    public static IServiceCollection RegisterApplicationDependencies(
        this IServiceCollection services
    )
    {
        services.AddTransient<IAccountEmailService, AccountEmailService>();
        services.AddTransient<IAuthenticationService, AuthenticationService>();
        services.AddTransient<IEventService, EventService>();
        services.AddTransient<IItemService, ItemService>();
        services.AddTransient<ISettingsService, SettingsService>();
        services.AddTransient<IUserService, UserService>();

        return services;
    }
}
