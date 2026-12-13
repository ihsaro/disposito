namespace Disposito.Domain.Entities;

public class Item : BaseEntity
{
    public required int EventId { get; set; }
    public int? GuestUserId { get; set; }
    public DateTime? UploadedAtUtc { get; set; }

    public Event Event { get; set; } = null!;
    public GuestUser? GuestUser { get; set; }
}
