using Domain.Primitives;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly EvaluacionDocenteDbContext _dbContext;
    private readonly IPublisher _publisher;

    public UnitOfWork(EvaluacionDocenteDbContext dbContext, IPublisher publisher)
    {
        _dbContext = dbContext;
        _publisher = publisher;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Obtener todas las entidades que tienen eventos de dominio
        var domainEvents = _dbContext.ChangeTracker
            .Entries<IHasDomainEvents>()
            .SelectMany(entry => entry.Entity.GetDomainEvents())
            .ToList();

        // Limpiar los eventos de las entidades
        _dbContext.ChangeTracker
            .Entries<IHasDomainEvents>()
            .ToList()
            .ForEach(entry => entry.Entity.ClearDomainEvents());

        // Guardar los cambios en la base de datos
        var result = await _dbContext.SaveChangesAsync(cancellationToken);

        // Publicar los eventos de dominio después de guardar
        foreach (var domainEvent in domainEvents)
        {
            await _publisher.Publish(domainEvent, cancellationToken);
        }

        return result;
    }
}
