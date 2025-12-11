using Domain.Specifications;
using Infrastructure.Persistence.Specifications;
using Domain.Primitives;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Common;

public class Repository<T, TId> : IRepository<T, TId> where T : AggregateRoot<TId> where TId : notnull
{
    protected readonly EvaluacionDocenteDbContext DbContext;

    public Repository(EvaluacionDocenteDbContext dbContext)
    {
        DbContext = dbContext;
    }

    public IQueryable<T> GetAll()
    {
        return DbContext.Set<T>().AsQueryable();
    }

    /// <summary>
    /// Retorna todas las entidades sin tracking para queries de solo lectura.
    /// Mejora el rendimiento al no rastrear cambios en las entidades.
    /// </summary>
    public IQueryable<T> GetAllNoTracking()
    {
        return DbContext.Set<T>().AsNoTracking().AsQueryable();
    }

    public void Add(T entity)
    {
        DbContext.Set<T>().Add(entity);
    }

    public async Task<T?> FirstOrDefaultAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        return await ApplySpecification(specification).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<T>> FindAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        return await ApplySpecification(specification).ToListAsync(cancellationToken);
    }

    public async Task<List<TResult>> FindWithProjectionAsync<TResult>(
        ISpecification<T> specification, 
        Expression<Func<T, TResult>> selector,
        CancellationToken cancellationToken = default)
    {
        var query = SpecificationEvaluatorWithProjection.GetQuery<T, TResult>(
            DbContext.Set<T>().AsQueryable(), 
            specification, 
            selector
        );

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<int> CountAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        return await ApplySpecification(specification, true).CountAsync(cancellationToken);
    }

    public void Remove(T entity)
    {
        DbContext.Set<T>().Remove(entity);
    }

    public void Update(T entity)
    {
        DbContext.Set<T>().Update(entity);
    }

    public async Task<T?> GetByIdAsync(TId id, CancellationToken cancellationToken = default)
    {
        var spec = new BaseSpecification<T>(e => e.Id.Equals(id));
        return await FirstOrDefaultAsync(spec, cancellationToken);
    }

    private IQueryable<T> ApplySpecification(ISpecification<T> spec, bool isForCounting = false)
    {
        return SpecificationEvaluator.GetQuery<T>(DbContext.Set<T>().AsQueryable(), spec, isForCounting);
    }
}