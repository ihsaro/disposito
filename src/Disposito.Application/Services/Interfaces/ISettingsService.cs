using Disposito.SharedKernel.Contracts.Settings;

namespace Disposito.Application.Services.Interfaces;

public interface ISettingsService
{
    Task<SettingsResponse> GetSettings(CancellationToken ct);
    Task<SettingsResponse> UpdateSettings(UpdateSettingsRequest request, CancellationToken ct);
}
