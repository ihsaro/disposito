namespace Disposito.Domain.Entities;

public class GuestUser : BaseEntity
{
    public List<Item> Items { get; set; } = [];
}
