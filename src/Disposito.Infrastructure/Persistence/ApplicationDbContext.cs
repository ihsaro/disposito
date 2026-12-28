using System.Reflection;
using Disposito.Domain.Architecture.Persistence.Interfaces;
using Disposito.Domain.Architecture.Session.Interfaces;
using Disposito.Domain.Entities;
using Disposito.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Disposito.Infrastructure.Persistence;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>,
        IApplicationDbContext
{
    private readonly ISessionAgent _session;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> context,
        ISessionAgent session
    )
        : base(context)
    {
        _session = session;
    }

    public async Task<int> CommitAsync(CancellationToken token)
    {
        SetAuditFields();
        return await SaveChangesAsync(token);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(builder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<Enum>().HaveConversion<string>();
    }

    private void SetAuditFields()
    {
        var entries = ChangeTracker
            .Entries<AuditableBaseEntity>()
            .Where(x => x.State is EntityState.Added or EntityState.Modified)
            .ToList();

        if (entries.Count == 0)
            return;

        var now = DateTime.UtcNow;
        var userId = _session.UserId;

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.CreatedBy = userId;
            }
            else
            {
                entry.Property(x => x.CreatedAt).IsModified = false;
                entry.Property(x => x.CreatedBy).IsModified = false;
            }

            entry.Entity.UpdatedAt = now;
            entry.Entity.UpdatedBy = userId;
        }
    }
}
