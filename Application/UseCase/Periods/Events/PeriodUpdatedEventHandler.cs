using Domain.DomainEvents.Period;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Periods.Events;

public class PeriodUpdatedEventHandler : INotificationHandler<PeriodUpdatedDomainEvent>
{
    private readonly ILogger<PeriodUpdatedEventHandler> _logger;

    public PeriodUpdatedEventHandler(ILogger<PeriodUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(PeriodUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de periodo
            _logger.LogInformation("Period updated: ID {PeriodId}, Number: {PeriodNumber}", 
                notification.Id, 
                notification.PeriodNumber);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar impacto en sesiones de evaluación activas
            // - Actualizar información en sistemas relacionados
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("PeriodUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing PeriodUpdatedDomainEvent for ID {PeriodId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}