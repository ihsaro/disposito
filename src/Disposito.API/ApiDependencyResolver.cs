using System.Text;
using Disposito.API.Authorization;
using Disposito.API.Identity;
using Disposito.API.Session;
using Disposito.Domain.Architecture.Identity;
using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Architecture.Session.Interfaces;
using Disposito.Domain.Constants;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Disposito.API;

public static class ApiDependencyResolver
{
    public static IServiceCollection RegisterApiDependencies(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.Section));
        services.AddScoped<ITokenAgent, TokenAgent>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>(
                (bearer, jwtOptions) =>
                {
                    var options = jwtOptions.Value;

                    // Keeps the claims as TokenAgent writes them, instead of mapping them
                    // to the long ClaimTypes names.
                    bearer.MapInboundClaims = false;
                    bearer.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = SessionValidator.Validate,
                    };
                    bearer.TokenValidationParameters = new TokenValidationParameters
                    {
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(options.SigningKey)
                        ),
                        NameClaimType = JwtRegisteredClaimNames.Sub,
                        RoleClaimType = Claims.Role,
                        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                        ValidAudience = options.Audience,
                        ValidIssuer = options.Issuer,
                    };
                }
            );
        services.AddScoped<IClaimsTransformation, ActiveRoleTransformation>();
        services.AddAuthorization();

        services.AddHttpContextAccessor();
        services.AddScoped<ISessionAgent, SessionAgent>();

        return services;
    }
}
