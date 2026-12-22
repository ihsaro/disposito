using System.Reflection;
using Disposito.Domain.Architecture.Persistence.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Disposito.Infrastructure.Persistence;

public class ApplicationDbContext
    : IdentityDbContext<IdentityUser<int>, IdentityRole<int>, int>,
        IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> context)
        : base(context) { }

    public async Task<int> CommitAsync(CancellationToken token)
    {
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
}
