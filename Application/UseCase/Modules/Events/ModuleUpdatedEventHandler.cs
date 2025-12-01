using Domain.DomainEvents.Module;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Modules.Events;

public class ModuleUpdatedEventHandler : INotificationHandler<ModuleUpdatedDomainEvent>
{
    private readonly ILogger<ModuleUpdatedEventHandler> _logger;

    public ModuleUpdatedEventHandler(ILogger<ModuleUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ModuleUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de módulo
            _logger.LogInformation("Module updated: ID {ModuleId}, Number: {ModuleNumber}", 
                notification.Id, 
                notification.ModuleNumber);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar impacto en sesiones de evaluación activas
            // - Actualizar información en sistemas relacionados
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ModuleUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ModuleUpdatedDomainEvent for ID {ModuleId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}