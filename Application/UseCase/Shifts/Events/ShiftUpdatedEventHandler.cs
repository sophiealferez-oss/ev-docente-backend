using Domain.DomainEvents.Shift;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Shifts.Events;

public class ShiftUpdatedEventHandler : INotificationHandler<ShiftUpdatedDomainEvent>
{
    private readonly ILogger<ShiftUpdatedEventHandler> _logger;

    public ShiftUpdatedEventHandler(ILogger<ShiftUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ShiftUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de turno
            _logger.LogInformation("Shift updated: ID {ShiftId}, Name: {Name}", 
                notification.Id, 
                notification.Name);

            // Aquí podríamos implementar lógica adicional como:
            // - Actualizar horarios afectados
            // - Notificar a usuarios afectados
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ShiftUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ShiftUpdatedDomainEvent for ID {ShiftId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}