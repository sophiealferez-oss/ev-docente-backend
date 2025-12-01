using Domain.DomainEvents.CustomQuestionAnswer;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.CustomQuestionAnswers.Events;

public class CustomQuestionAnswerUpdatedEventHandler : INotificationHandler<CustomQuestionAnswerUpdatedDomainEvent>
{
    private readonly ILogger<CustomQuestionAnswerUpdatedEventHandler> _logger;

    public CustomQuestionAnswerUpdatedEventHandler(ILogger<CustomQuestionAnswerUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(CustomQuestionAnswerUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización
            _logger.LogInformation("CustomQuestionAnswer with ID {QuestionAnswerId} was updated. Answer: {Answer}", 
                notification.Id,
                notification.StudentAnswer);

            // Aquí podríamos implementar lógica adicional como:
            // - Analizar si el cambio afecta el flujo de evaluación
            // - Actualizar métricas de la sesión
            // - Validar la nueva respuesta si es necesario
            
            stopwatch.Stop();
            _logger.LogInformation("CustomQuestionAnswerUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing CustomQuestionAnswerUpdatedDomainEvent for ID {QuestionAnswerId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}