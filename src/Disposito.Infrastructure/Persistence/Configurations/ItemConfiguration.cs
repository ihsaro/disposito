using Disposito.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Disposito.Infrastructure.Persistence.Configurations;

public class ItemConfiguration : BaseEntityConfiguration<Item>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Item> builder)
    {
        builder.Property(x => x.ContentType).IsRequired();
        builder.Property(x => x.FileName).IsRequired();
        builder.Property(x => x.FileReference).IsRequired();
        builder.Property(x => x.IsApproved).IsRequired();
        builder.Property(x => x.Size).IsRequired();
        builder.Property(x => x.UploadedAtUtc).IsRequired();

        // Items are looked up by event, and by the user who uploaded them within it.
        builder.HasIndex(x => new { x.EventId, x.CreatedBy });
    }
}
