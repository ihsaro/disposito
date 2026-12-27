using Disposito.Domain.Architecture.Email;
using Disposito.Domain.Architecture.Email.Interfaces;
using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Architecture.Persistence.Interfaces;
using Disposito.Domain.Architecture.Storage;
using Disposito.Domain.Architecture.Storage.Interfaces;
using Disposito.Domain.Repositories;
using Disposito.Infrastructure.Email;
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
            .AddIdentityCore<IdentityUser<int>>(options =>
            {
                options.Tokens.PasswordResetTokenProvider = PasswordResetTokenOptions.ProviderName;
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole<int>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            // Confirms the emails, with tokens lasting 24 hours.
            .AddTokenProvider<DataProtectorTokenProvider<IdentityUser<int>>>(
                TokenOptions.DefaultProvider
            )
            .AddTokenProvider<PasswordResetTokenProvider>(PasswordResetTokenOptions.ProviderName);

        // Holds the keys protecting the tokens above, which stop working if these are lost.
        services.AddDataProtection();

        services.AddScoped<IIdentityAgent, IdentityAgent>();

        // Checked at startup, as a missing setting would otherwise only show once someone signs up.
        services
            .AddOptions<EmailOptions>()
            .Bind(configuration.GetSection(EmailOptions.Section))
            .Validate(
                x => x is { Host.Length: > 0, Port: > 0, SenderAddress.Length: > 0 },
                "Email:Host, Email:Port and Email:SenderAddress are needed for sending emails."
            )
            .Validate(
                x => Uri.TryCreate(x.WebsiteUrl, UriKind.Absolute, out _),
                "Email:WebsiteUrl has to be the full address of the website, for the links in the emails."
            )
            .ValidateOnStart();
        services.AddSingleton<IEmailAgent, EmailAgent>();

        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.Section));
        services.AddScoped<IStorageAgent, StorageAgent>();

        return services;
    }
}
