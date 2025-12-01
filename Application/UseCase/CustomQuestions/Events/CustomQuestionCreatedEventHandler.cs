
using Domain.DomainEvents.CustomQuestion;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.CustomQuestions.Events;

public class CustomQuestionCreatedEventHandler : INotificationHandler<CustomQuestionCreatedDomainEvent>
{
    private readonly ILogger<CustomQuestionCreatedEventHandler> _logger;

    public CustomQuestionCreatedEventHandler(ILogger<CustomQuestionCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(CustomQuestionCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // Registrar métricas de negocio
            _logger.LogInformation("New custom question generated: ID {QuestionId} for evaluation session {SessionId}, professor {ProfessorId}",
                notification.Id,
                notification.EvaluationSessionId,
                notification.ProfessorId);

            // Aquí podríamos implementar lógica adicional como:
            // - Enviar la pregunta personalizada al estudiante vía WhatsApp
            // - Registrar que se generó una pregunta IA para esta sesión
            // - Actualizar métricas de uso de IA

            stopwatch.Stop();
            _logger.LogInformation("CustomQuestionCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);

            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing CustomQuestionCreatedDomainEvent for ID {QuestionId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}
