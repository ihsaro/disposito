using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Architecture.Persistence.Interfaces;
using Disposito.Domain.Architecture.Storage;
using Disposito.Domain.Architecture.Storage.Interfaces;
using Disposito.Domain.Repositories;
using Disposito.Infrastructure.Identity;
using Disposito.Infrastructure.Persistence;
using Disposito.Infrastructure.Repositories;
using Disposito.Infrastructure.Storage;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Disposito.Infrastructure;

public static class InfrastructureDependencyResolver
{
    public static IServiceCollection RegisterInfrastructureDependencies(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Disposito"))
        );
        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>()
        );
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        services
            .AddIdentityCore<IdentityUser<int>>(options => options.User.RequireUniqueEmail = true)
            .AddRoles<IdentityRole<int>>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        services.AddScoped<IIdentityAgent, IdentityAgent>();

        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.Section));
        services.AddScoped<IStorageAgent, StorageAgent>();

        return services;
    }
}
