using Domain.DomainEvents.EvaluationSession;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.EvaluationSessions.Events;

public class EvaluationSessionUpdatedEventHandler : INotificationHandler<EvaluationSessionUpdatedDomainEvent>
{
    private readonly ILogger<EvaluationSessionUpdatedEventHandler> _logger;

    public EvaluationSessionUpdatedEventHandler(ILogger<EvaluationSessionUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(EvaluationSessionUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de sesión
            _logger.LogInformation("Evaluation session updated: ID {SessionId}, Status: {Status}", 
                notification.EvaluationSessionId, 
                notification.Status);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar si el cambio de estado afecta otras partes del sistema
            // - Actualizar caches
            // - Enviar notificaciones si el estado cambia a cerrado
            
            stopwatch.Stop();
            _logger.LogInformation("EvaluationSessionUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing EvaluationSessionUpdatedDomainEvent for ID {SessionId}", notification.EvaluationSessionId);
            return Task.CompletedTask;
        }
    }
}