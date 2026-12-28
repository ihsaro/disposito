using Disposito.Domain.Entities;
using Disposito.SharedKernel.Contracts.Settings;

namespace Disposito.Application.Mappers;

public static class SettingsMappers
{
    extension(ApplicationSettings src)
    {
        public SettingsResponse ToSettingsResponse()
        {
            return new SettingsResponse(
                IsRegistrationApprovalRequired: src.IsRegistrationApprovalRequired
            );
        }
    }

    extension(UpdateSettingsRequest src)
    {
        public void ApplyTo(ApplicationSettings dest)
        {
            dest.IsRegistrationApprovalRequired = src.IsRegistrationApprovalRequired;
        }
    }
}
