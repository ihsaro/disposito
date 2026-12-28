namespace Disposito.Domain.Entities;

/// <summary>
/// What admins choose for the whole application, in the only row of its table
/// </summary>
public class ApplicationSettings : AuditableBaseEntity
{
    public required bool IsRegistrationApprovalRequired { get; set; }
}
