using Domain.DomainEvents.EvaluationSession;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.EvaluationSessions.Events;

public class EvaluationSessionDeletedEventHandler : INotificationHandler<EvaluationSessionDeletedDomainEvent>
{
    private readonly ILogger<EvaluationSessionDeletedEventHandler> _logger;

    public EvaluationSessionDeletedEventHandler(ILogger<EvaluationSessionDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(EvaluationSessionDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de sesión
            _logger.LogInformation("Evaluation session deleted: ID {SessionId}, Student {StudentId}, Professor {ProfessorId}", 
                notification.EvaluationSessionId, 
                notification.StudentId,
                notification.ProfessorId);

            // Aquí podríamos implementar lógica adicional como:
            // - Limpiar respuestas asociadas a la sesión
            // - Actualizar métricas de rendimiento
            // - Registrar en sistemas de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("EvaluationSessionDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing EvaluationSessionDeletedDomainEvent for ID {SessionId}", notification.EvaluationSessionId);
            return Task.CompletedTask;
        }
    }
}