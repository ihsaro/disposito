namespace Disposito.Domain.Entities;

public class AdminUser : BaseEntity
{
    public required bool IsSuperadmin { get; set; }

    public List<Event> Events { get; set; } = [];
}
