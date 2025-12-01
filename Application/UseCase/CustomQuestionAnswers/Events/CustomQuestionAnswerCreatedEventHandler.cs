using Domain.DomainEvents.CustomQuestionAnswer;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.CustomQuestionAnswers.Events;

public class CustomQuestionAnswerCreatedEventHandler : INotificationHandler<CustomQuestionAnswerCreatedDomainEvent>
{
    private readonly ILogger<CustomQuestionAnswerCreatedEventHandler> _logger;

    public CustomQuestionAnswerCreatedEventHandler(ILogger<CustomQuestionAnswerCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(CustomQuestionAnswerCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de negocio
            _logger.LogInformation("New custom question answer created: ID {QuestionAnswerId} for question {QuestionId} in session {SessionId}", 
                notification.Id, 
                notification.CustomQuestionId,
                notification.EvaluationSessionId);

            // Aquí podríamos implementar lógica adicional como:
            // - Procesar la respuesta del estudiante con IA
            // - Actualizar estado de la sesión
            // - Enviar notificación al profesor si es necesario
            
            stopwatch.Stop();
            _logger.LogInformation("CustomQuestionAnswerCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing CustomQuestionAnswerCreatedDomainEvent for ID {QuestionAnswerId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}