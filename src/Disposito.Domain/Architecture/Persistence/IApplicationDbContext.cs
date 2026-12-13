namespace Disposito.Domain.Architecture.Persistence;

public interface IApplicationDbContext
{
    Task<int> CommitAsync(CancellationToken token);
}
