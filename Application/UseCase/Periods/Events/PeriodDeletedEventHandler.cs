using Domain.DomainEvents.Period;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Periods.Events;

public class PeriodDeletedEventHandler : INotificationHandler<PeriodDeletedDomainEvent>
{
    private readonly ILogger<PeriodDeletedEventHandler> _logger;

    public PeriodDeletedEventHandler(ILogger<PeriodDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(PeriodDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de periodo
            _logger.LogInformation("Period deleted: ID {PeriodId}, Number: {PeriodNumber}", 
                notification.Id, 
                notification.PeriodNumber);

            // Aquí podríamos implementar lógica adicional como:
            // - Cancelar sesiones de evaluación relacionadas
            // - Notificar a estudiantes afectados
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("PeriodDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing PeriodDeletedDomainEvent for ID {PeriodId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}