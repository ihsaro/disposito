namespace Disposito.Domain.Entities;

public class Item : AuditableBaseEntity
{
    public required string ContentType { get; set; }
    public required int EventId { get; set; }
    public required string FileName { get; set; }
    public required string FileReference { get; set; }
    public required bool IsApproved { get; set; }
    public required long Size { get; set; }
    public required DateTime UploadedAtUtc { get; set; }

    public Event Event { get; set; } = null!;
}
