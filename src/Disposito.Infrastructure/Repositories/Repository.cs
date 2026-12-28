using System.Linq.Expressions;
using Disposito.Domain.Architecture.Specification.Interfaces;
using Disposito.Domain.Entities;
using Disposito.Domain.Repositories;
using Disposito.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Disposito.Infrastructure.Repositories;

internal class Repository<T> : IRepository<T>
    where T : BaseEntity
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> Table;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        Table = _context.Set<T>();
    }

    public virtual void Create(IEnumerable<T> entities) => Table.AddRange([.. entities]);

    public virtual void Create(T entity) => Table.Add(entity);

    public virtual async Task<int> CountAsync(
        ISpecification<T> specification,
        CancellationToken cancellationToken = default
    ) => await ApplySpecification(specification).CountAsync(cancellationToken);

    public virtual void Delete(T entity) => Table.Remove(entity);

    public virtual void Delete(IEnumerable<T> entities)
    {
        foreach (var entity in entities)
            Delete(entity);
    }

    public virtual void Update(T entity) => Table.Update(entity);

    public virtual void Update(IEnumerable<T> entities)
    {
        foreach (var entity in entities)
        {
            Table.Update(entity);
        }
    }

    public virtual async Task<IEnumerable<T>> ListAsync(
        CancellationToken cancellationToken = default
    ) => await Table.ToListAsync(cancellationToken);

    public virtual async Task<IEnumerable<T>> ListAsync(
        ISpecification<T> specification,
        CancellationToken cancellationToken = default
    ) => await ApplySpecification(specification).ToListAsync(cancellationToken);

    public virtual async Task<T?> GetAsync(
        ISpecification<T> specification,
        CancellationToken cancellationToken = default
    ) => await ApplySpecification(specification).FirstOrDefaultAsync(cancellationToken);

    public virtual async Task<T?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default
    ) => await Table.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public virtual async Task<bool> ExistsAsync(
        ISpecification<T> specification,
        CancellationToken cancellationToken = default
    ) => await ApplySpecification(specification).AnyAsync(cancellationToken);

    public virtual async Task<T?> FirstOrDefaultAsync(
        CancellationToken cancellationToken = default
    ) => await Table.OrderBy(x => x.Id).FirstOrDefaultAsync(cancellationToken);

    public virtual async Task<long> SumAsync(
        ISpecification<T> specification,
        Expression<Func<T, long>> selector,
        CancellationToken cancellationToken = default
    ) => await ApplySpecification(specification).SumAsync(selector, cancellationToken);

    private IQueryable<T> ApplySpecification(ISpecification<T> specification)
    {
        var query = Table.AsQueryable();

        if (specification.Criteria is not null)
            query = query.Where(specification.Criteria);

        query = specification.Includes.Aggregate(query, (current, include) =>
            current.Include(include)
        );

        query = specification.IncludeStrings.Aggregate(query, (current, include) =>
            current.Include(include)
        );

        return query;
    }
}
