using Domain.Primitives;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Domain.Abstractions;

public interface IRepository<T, TId> where T : AggregateRoot<TId> where TId : notnull
{
    IQueryable<T> GetAll();
    Task<T?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);
    void Add(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<T?> FirstOrDefaultAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);
    Task<List<T>> FindAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);
    Task<List<TResult>> FindWithProjectionAsync<TResult>(
        ISpecification<T> specification, 
        Expression<Func<T, TResult>> selector,
        CancellationToken cancellationToken = default);
    Task<int> CountAsync(ISpecification<T> specification, CancellationToken cancellationToken = default);
}
