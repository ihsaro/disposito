namespace Disposito.SharedKernel.Contracts.Settings;

/// <param name="IsRegistrationApprovalRequired">Whether an admin has to approve the people who sign up</param>
public record SettingsResponse(bool IsRegistrationApprovalRequired);
