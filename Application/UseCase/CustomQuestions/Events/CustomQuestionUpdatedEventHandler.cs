using Domain.DomainEvents.CustomQuestion;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.CustomQuestions.Events;

public class CustomQuestionUpdatedEventHandler : INotificationHandler<CustomQuestionUpdatedDomainEvent>
{
    private readonly ILogger<CustomQuestionUpdatedEventHandler> _logger;

    public CustomQuestionUpdatedEventHandler(ILogger<CustomQuestionUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(CustomQuestionUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de pregunta personalizada
            _logger.LogInformation("Custom question updated: ID {QuestionId}, Statement: {Statement}", 
                notification.Id, 
                notification.StatementCustom);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar impacto en sesiones de evaluación activas
            // - Actualizar respuestas relacionadas si es necesario
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("CustomQuestionUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing CustomQuestionUpdatedDomainEvent for ID {QuestionId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}