using Domain.DomainEvents.Module;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Modules.Events;

public class ModuleDeletedEventHandler : INotificationHandler<ModuleDeletedDomainEvent>
{
    private readonly ILogger<ModuleDeletedEventHandler> _logger;

    public ModuleDeletedEventHandler(ILogger<ModuleDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ModuleDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de módulo
            _logger.LogInformation("Module deleted: ID {ModuleId}",
                notification.ModuleId);

            // Aquí podríamos implementar lógica adicional como:
            // - Cancelar sesiones de evaluación relacionadas
            // - Eliminar asignaturas asociadas
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ModuleDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ModuleDeletedDomainEvent for ID {ModuleId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}