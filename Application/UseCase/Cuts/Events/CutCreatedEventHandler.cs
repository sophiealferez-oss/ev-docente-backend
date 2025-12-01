using Domain.DomainEvents.Cut;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Cuts.Events;

public class CutCreatedEventHandler : INotificationHandler<CutCreatedDomainEvent>
{
    private readonly ILogger<CutCreatedEventHandler> _logger;

    public CutCreatedEventHandler(ILogger<CutCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(CutCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de creación de corte
            _logger.LogInformation("New cut created: ID {CutId} for subject {SubjectId}, number {CutNumber}", 
                notification.Id, 
                notification.SubjectId,
                notification.CutNumber);

            // Aquí podríamos implementar lógica adicional como:
            // - Actualizar calendario académico
            // - Enviar notificaciones relevantes
            // - Registrar en sistemas de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("CutCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing CutCreatedDomainEvent for ID {CutId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}