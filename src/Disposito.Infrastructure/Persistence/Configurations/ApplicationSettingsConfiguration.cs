using Disposito.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Disposito.Infrastructure.Persistence.Configurations;

public class ApplicationSettingsConfiguration : BaseEntityConfiguration<ApplicationSettings>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ApplicationSettings> builder)
    {
        builder.Property(x => x.IsRegistrationApprovalRequired).IsRequired();

        // The only row there is, so that saving the settings never has to create it. Its dates are fixed,
        // as they would otherwise change with every migration.
        var createdAt = new DateTime(2026, 12, 28, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new ApplicationSettings
            {
                Id = 1,
                CreatedAt = createdAt,
                IsRegistrationApprovalRequired = false,
                UpdatedAt = createdAt,
            }
        );
    }
}
