using Domain.DomainEvents.BaseQuestion;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.BaseQuestions.Events;

public class BaseQuestionCreatedEventHandler : INotificationHandler<BaseQuestionCreatedDomainEvent>
{
    private readonly ILogger<BaseQuestionCreatedEventHandler> _logger;

    public BaseQuestionCreatedEventHandler(ILogger<BaseQuestionCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(BaseQuestionCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de creación de pregunta base
            _logger.LogInformation("New base question created: ID {QuestionId}, Statement: {Statement}, Type: {Type}, Cut: {CutNumber}",
                notification.BaseQuestionId,
                notification.Statement,
                notification.QuestionType,
                notification.CutNumber);

            // Aquí podríamos implementar lógica adicional como:
            // - Actualizar cachés
            // - Enviar notificaciones a administradores
            // - Registrar en sistemas de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("BaseQuestionCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing BaseQuestionCreatedDomainEvent for ID {QuestionId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}