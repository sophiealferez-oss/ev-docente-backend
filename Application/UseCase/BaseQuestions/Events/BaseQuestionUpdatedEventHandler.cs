using Domain.DomainEvents.BaseQuestion;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.BaseQuestions.Events;

public class BaseQuestionUpdatedEventHandler : INotificationHandler<BaseQuestionUpdatedDomainEvent>
{
    private readonly ILogger<BaseQuestionUpdatedEventHandler> _logger;

    public BaseQuestionUpdatedEventHandler(ILogger<BaseQuestionUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(BaseQuestionUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de pregunta base
            _logger.LogInformation("Base question updated: ID {QuestionId}, New Statement: {Statement}", 
                notification.Id, 
                notification.Statement);

            // Aquí podríamos implementar lógica adicional como:
            // - Actualizar cachés
            // - Validar impacto en sesiones de evaluación existentes
            // - Registrar en sistemas de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("BaseQuestionUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing BaseQuestionUpdatedDomainEvent for ID {QuestionId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}