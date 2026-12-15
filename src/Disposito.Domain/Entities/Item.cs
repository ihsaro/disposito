namespace Disposito.Domain.Entities;

public class Item : AuditableBaseEntity
{
    public required int EventId { get; set; }
    public DateTime? UploadedAtUtc { get; set; }

    public Event Event { get; set; } = null!;
}
