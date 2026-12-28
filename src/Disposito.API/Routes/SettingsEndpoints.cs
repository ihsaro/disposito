using Disposito.API.Authorization;
using Disposito.Application.Services.Interfaces;
using Disposito.SharedKernel.Contracts.Settings;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Disposito.API.Routes;

public static class SettingsEndpoints
{
    public static IEndpointRouteBuilder MapSettingsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("settings")
            .WithTags("Settings")
            .RequireAuthorization(Policies.AdminOnly);

        group.MapGet("", GetSettings);
        group.MapPut("", UpdateSettings);

        return app;
    }

    private static async Task<Ok<SettingsResponse>> GetSettings(
        [FromServices] ISettingsService settingsService,
        CancellationToken ct
    ) => TypedResults.Ok(await settingsService.GetSettings(ct));

    private static async Task<Ok<SettingsResponse>> UpdateSettings(
        [FromBody] UpdateSettingsRequest request,
        [FromServices] ISettingsService settingsService,
        CancellationToken ct
    ) => TypedResults.Ok(await settingsService.UpdateSettings(request, ct));
}
