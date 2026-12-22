namespace Disposito.Domain.Architecture.Persistence.Interfaces;

public interface IApplicationDbContext
{
    Task<int> CommitAsync(CancellationToken token);
}
