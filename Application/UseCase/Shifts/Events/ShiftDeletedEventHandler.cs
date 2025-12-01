using Domain.DomainEvents.Shift;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Shifts.Events;

public class ShiftDeletedEventHandler : INotificationHandler<ShiftDeletedDomainEvent>
{
    private readonly ILogger<ShiftDeletedEventHandler> _logger;

    public ShiftDeletedEventHandler(ILogger<ShiftDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ShiftDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de turno
            _logger.LogInformation("Shift deleted: ID {ShiftId}, Name: {Name}", 
                notification.Id, 
                notification.Name);

            // Aquí podríamos implementar lógica adicional como:
            // - Reasignar usuarios afectados
            // - Cancelar sesiones afectadas
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ShiftDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ShiftDeletedDomainEvent for ID {ShiftId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}