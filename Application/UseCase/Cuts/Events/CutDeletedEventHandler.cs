using Domain.DomainEvents.Cut;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Cuts.Events;

public class CutDeletedEventHandler : INotificationHandler<CutDeletedDomainEvent>
{
    private readonly ILogger<CutDeletedEventHandler> _logger;

    public CutDeletedEventHandler(ILogger<CutDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(CutDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de corte
            _logger.LogInformation("Cut deleted: ID {CutId} for ModuleSubject {ModuleSubjectId}", 
                notification.CutId, 
                notification.ModuleSubjectId);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar si el corte tenía sesiones activas
            // - Actualizar estado de sesiones afectadas
            // - Registrar en sistemas de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("CutDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing CutDeletedDomainEvent for ID {CutId}", notification.CutId);
            return Task.CompletedTask;
        }
    }
}