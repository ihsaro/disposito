using Disposito.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Disposito.Infrastructure.Persistence.Configurations;

public class EventConfiguration : BaseEntityConfiguration<Event>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Event> builder)
    {
        builder.Property(x => x.IsPublished).IsRequired();
        builder.Property(x => x.Name).IsRequired();
        builder.Property(x => x.StartDate).IsRequired();
    }
}
