using Domain.Primitives;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence.Repositories;

internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly EvaluacionDocenteDbContext _dbContext;
    private readonly IPublisher _publisher;
    private readonly ILogger<UnitOfWork> _logger;

    public UnitOfWork(
        EvaluacionDocenteDbContext dbContext, 
        IPublisher publisher,
        ILogger<UnitOfWork> logger)
    {
        _dbContext = dbContext;
        _publisher = publisher;
        _logger = logger;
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

        int result;
        
        try
        {
            // Guardar los cambios en la base de datos
            result = await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            // Loguear el error de concurrencia con contexto
            _logger.LogError(ex, 
                "Error de concurrencia al guardar cambios. Entidades afectadas: {EntryCount}. " +
                "Esto puede ocurrir cuando múltiples usuarios modifican el mismo registro simultáneamente.",
                ex.Entries.Count);
            
            // Re-lanzar la excepción para que el handler pueda decidir cómo manejarla
            throw;
        }
        catch (DbUpdateException ex)
        {
            // Loguear errores de actualización de BD con contexto
            _logger.LogError(ex, 
                "Error al guardar cambios en la base de datos. " +
                "Inner exception: {InnerMessage}",
                ex.InnerException?.Message ?? "N/A");
            
            throw;
        }

        // Publicar los eventos de dominio después de guardar exitosamente
        // Cada evento se publica en su propio try-catch para no interrumpir otros eventos
        foreach (var domainEvent in domainEvents)
        {
            try
            {
                await _publisher.Publish(domainEvent, cancellationToken);
            }
            catch (Exception ex)
            {
                // Loguear el error pero continuar con los demás eventos
                // Los eventos de dominio fallidos no deberían hacer rollback de los cambios ya guardados
                _logger.LogError(ex, 
                    "Error al publicar evento de dominio {EventType}. " +
                    "Los cambios en BD ya fueron guardados exitosamente.",
                    domainEvent.GetType().Name);
                
                // Nota: En un sistema de producción más robusto, se podría implementar
                // un Outbox Pattern para garantizar que los eventos eventualmente se procesen
            }
        }

        return result;
    }
}
