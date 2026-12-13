namespace Disposito.Domain.Entities;

public class Event : BaseEntity
{
    public required int AdminUserId { get; set; }
    public string? Description { get; set; }
    public required DateOnly EndDate { get; set; }
    public required bool IsAnonymous { set; get; }
    public required bool IsVisible { set; get; }
    public required string Name { get; set; }
    public required DateOnly StartDate { get; set; }

    public AdminUser AdminUser { get; set; } = null!;

    public List<Item> Items { get; set; } = [];
}
