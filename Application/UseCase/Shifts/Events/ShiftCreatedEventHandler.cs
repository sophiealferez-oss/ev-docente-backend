using Domain.DomainEvents.Shift;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Shifts.Events;

public class ShiftCreatedEventHandler : INotificationHandler<ShiftCreatedDomainEvent>
{
    private readonly ILogger<ShiftCreatedEventHandler> _logger;

    public ShiftCreatedEventHandler(ILogger<ShiftCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ShiftCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de creación de turno
            _logger.LogInformation("New shift created: ID {ShiftId}, Name: {Name}", 
                notification.Id, 
                notification.Name);

            // Aquí podríamos implementar lógica adicional como:
            // - Enviar notificación a administradores
            // - Registrar en sistema de auditoría
            // - Actualizar horarios disponibles
            
            stopwatch.Stop();
            _logger.LogInformation("ShiftCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ShiftCreatedDomainEvent for ID {ShiftId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}