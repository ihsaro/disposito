using Disposito.SharedKernel.Contracts.Settings;

namespace Disposito.Web.Components.Shared;

public class SettingsForm
{
    public bool IsRegistrationApprovalRequired { get; set; }

    public static SettingsForm From(SettingsResponse settings) =>
        new() { IsRegistrationApprovalRequired = settings.IsRegistrationApprovalRequired };

    public UpdateSettingsRequest ToRequest() =>
        new() { IsRegistrationApprovalRequired = IsRegistrationApprovalRequired };
}
