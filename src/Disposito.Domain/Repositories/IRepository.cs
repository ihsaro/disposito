using System.Linq.Expressions;
using Disposito.Domain.Architecture.Specification.Interfaces;
using Disposito.Domain.Entities;

namespace Disposito.Domain.Repositories;

public interface IRepository<T>
    where T : BaseEntity
{
    /// <summary>
    /// Creates entities of generic type T into the repository context
    /// </summary>
    /// <param name="entities">Entities to be created</param>
    void Create(IEnumerable<T> entities);

    /// <summary>
    /// Creates entity of generic type T into the repository context
    /// </summary>
    /// <param name="entity">Entity to be created</param>
    void Create(T entity);

    /// <summary>
    /// Get count of entities matching specification
    /// </summary>
    /// <param name="specification">Specification to be matched with</param>
    /// <param name="ct">Cancellation token</param>
    Task<int> CountAsync(ISpecification<T> specification, CancellationToken ct = default);

    /// <summary>
    /// Deletes entity of generic type T from the repository context
    /// </summary>
    /// <param name="entity">Entity to be deleted</param>
    void Delete(T entity);

    /// <summary>
    ///     Deletes entities of generic type T from the repository context
    /// </summary>
    /// <param name="entities">Entities to be deleted</param>
    void Delete(IEnumerable<T> entities);

    /// <summary>
    /// Checks if record exists based on specification
    /// </summary>
    /// <param name="specification">Specification condition</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Boolean if record exist/s or not</returns>
    Task<bool> ExistsAsync(ISpecification<T> specification, CancellationToken ct = default);

    /// <summary>
    /// Gets the entity with the lowest id, which suits tables made of a single row
    /// </summary>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Entity of type T, or null if there is none</returns>
    Task<T?> FirstOrDefaultAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets a record based on specification
    /// </summary>
    /// <param name="specification">Specification condition</param>
    /// <param name="token">Cancellation token</param>
    /// <returns>Entity of type T</returns>
    Task<T?> GetAsync(ISpecification<T> specification, CancellationToken token = default);

    /// <summary>
    /// Gets 1 entity of generic type T based on an id, while not loading the related entities within,
    /// so overriding this method is recommended in case related entities need to be loaded.
    /// </summary>
    /// <param name="id">Id of the entity to be fetched</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Entity of type T</returns>
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Gets all entities of generic type T, while not loading the related entities within,
    /// so overriding this method is recommended in case related entities need to be loaded.
    /// </summary>
    /// <param name="ct">Cancellation token</param>
    /// <returns>IEnumerable of entities of type T</returns>
    Task<IEnumerable<T>> ListAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets all entities of generic type T, while not loading the related entities within, based on a specification,
    /// so overriding this method is recommended in case related entities need to be loaded.
    /// </summary>
    /// <param name="specification">Specification condition</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>IEnumerable of entities of type T</returns>
    Task<IEnumerable<T>> ListAsync(ISpecification<T> specification, CancellationToken ct = default);

    /// <summary>
    /// Adds up a number of the entities matching specification
    /// </summary>
    /// <param name="specification">Specification to be matched with</param>
    /// <param name="selector">Number to be added up</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Total, which is 0 if no entity matches</returns>
    Task<long> SumAsync(
        ISpecification<T> specification,
        Expression<Func<T, long>> selector,
        CancellationToken ct = default
    );

    /// <summary>
    /// Updates an entity
    /// </summary>
    /// <param name="entity">Entity to be updated</param>
    void Update(T entity);

    /// <summary>
    /// Updates multiple entities
    /// </summary>
    /// <param name="entities">Entities to be updated</param>
    void Update(IEnumerable<T> entities);
}
