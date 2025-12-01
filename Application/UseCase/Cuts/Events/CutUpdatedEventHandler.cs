using Domain.DomainEvents.Cut;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Cuts.Events;

public class CutUpdatedEventHandler : INotificationHandler<CutUpdatedDomainEvent>
{
    private readonly ILogger<CutUpdatedEventHandler> _logger;

    public CutUpdatedEventHandler(ILogger<CutUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(CutUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de corte
            _logger.LogInformation("Cut updated: ID {CutId} for subject {SubjectId}", 
                notification.Id, 
                notification.SubjectId);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar impacto en sesiones de evaluación activas
            // - Actualizar cachés relacionados
            // - Registrar en sistemas de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("CutUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing CutUpdatedDomainEvent for ID {CutId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}