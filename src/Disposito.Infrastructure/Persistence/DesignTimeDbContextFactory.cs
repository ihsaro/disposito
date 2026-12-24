using Disposito.Domain.Architecture.Session.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Disposito.Infrastructure.Persistence;

/// <summary>
/// Creates the context for the dotnet ef commands, so they run from this project without the API
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    // Same variable that overrides the connection string of the API.
    private const string ConnectionStringVariable = "ConnectionStrings__Disposito";

    // Database of compose.yaml, which is for local use only.
    private const string LocalConnectionString =
        "Host=localhost;Port=5432;Database=disposito;Username=postgres;Password=postgres";

    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable)
            ?? LocalConnectionString;

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new ApplicationDbContext(options, new DesignTimeSession());
    }

    // There is no user behind a command, and the context only needs one to set the audit fields.
    private class DesignTimeSession : ISessionAgent
    {
        public int UserId => 0;

        public bool IsInRole(string role) => false;
    }
}
