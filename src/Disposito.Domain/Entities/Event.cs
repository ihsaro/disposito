namespace Disposito.Domain.Entities;

public class Event : AuditableBaseEntity
{
    public string? Description { get; set; }
    public DateOnly? EndDate { get; set; }
    public required bool IsPublished { set; get; }
    public required string Name { get; set; }
    public int? PerPersonItemLimit { get; set; }
    public int? PerPersonMegabyteLimit { get; set; }
    public required DateOnly StartDate { get; set; }

    public List<Item> Items { get; set; } = [];
}
