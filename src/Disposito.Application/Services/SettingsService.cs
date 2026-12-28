using Disposito.Application.Mappers;
using Disposito.Application.Services.Interfaces;
using Disposito.Domain.Architecture.Persistence.Interfaces;
using Disposito.Domain.Entities;
using Disposito.Domain.Repositories;
using Disposito.SharedKernel.Contracts.Settings;

namespace Disposito.Application.Services;

public class SettingsService(
    IApplicationDbContext db,
    IRepository<ApplicationSettings> settingsRepository
) : ISettingsService
{
    public async Task<SettingsResponse> GetSettings(CancellationToken ct)
    {
        var settings = await GetSingleRow(ct);

        return settings.ToSettingsResponse();
    }

    public async Task<SettingsResponse> UpdateSettings(
        UpdateSettingsRequest request,
        CancellationToken ct
    )
    {
        var settings = await GetSingleRow(ct);

        request.ApplyTo(settings);

        settingsRepository.Update(settings);
        await db.CommitAsync(ct);

        return settings.ToSettingsResponse();
    }

    // Added by the migration that created the table, and never deleted.
    private async Task<ApplicationSettings> GetSingleRow(CancellationToken ct) =>
        await settingsRepository.FirstOrDefaultAsync(ct)
        ?? throw new InvalidOperationException("The settings are missing from the database.");
}
