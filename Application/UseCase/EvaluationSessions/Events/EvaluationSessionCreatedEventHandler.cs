
using Domain.DomainEvents.EvaluationSession;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.EvaluationSessions.Events;

public class EvaluationSessionCreatedEventHandler : INotificationHandler<EvaluationSessionCreatedDomainEvent>
{
    private readonly ILogger<EvaluationSessionCreatedEventHandler> _logger;

    public EvaluationSessionCreatedEventHandler(ILogger<EvaluationSessionCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(EvaluationSessionCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // Registrar métricas de negocio
            _logger.LogInformation("New evaluation session created: ID {SessionId}, Student {StudentId}, Professor {ProfessorId}, ModuleSubject {ModuleSubjectId}",
                notification.EvaluationSessionId,
                notification.StudentId,
                notification.ProfessorId,
                notification.ModuleSubjectId);

            // Aquí podríamos implementar lógica adicional como:
            // - Enviar notificaciones al estudiante sobre la nueva sesión
            // - Registrar la sesión en un sistema de monitoreo
            // - Iniciar un proceso de seguimiento para asegurar que se complete

            stopwatch.Stop();
            _logger.LogInformation("EvaluationSessionCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);

            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing EvaluationSessionCreatedDomainEvent for ID {SessionId}", notification.EvaluationSessionId);
            return Task.CompletedTask;
        }
    }
}
