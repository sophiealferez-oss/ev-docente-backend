using Domain.DomainEvents.Period;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Periods.Events;

public class PeriodCreatedEventHandler : INotificationHandler<PeriodCreatedDomainEvent>
{
    private readonly ILogger<PeriodCreatedEventHandler> _logger;

    public PeriodCreatedEventHandler(ILogger<PeriodCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(PeriodCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de creación de periodo
            _logger.LogInformation("New period created: ID {PeriodId}, Number: {PeriodNumber}, Program: {ProgramId}", 
                notification.Id, 
                notification.PeriodNumber,
                notification.ProgramId);

            // Aquí podríamos implementar lógica adicional como:
            // - Configurar estructura base (módulos)
            // - Enviar notificación a coordinadores
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("PeriodCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing PeriodCreatedDomainEvent for ID {PeriodId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}