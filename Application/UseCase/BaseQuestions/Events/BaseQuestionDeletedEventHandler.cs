using Domain.DomainEvents.BaseQuestion;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.BaseQuestions.Events;

public class BaseQuestionDeletedEventHandler : INotificationHandler<BaseQuestionDeletedDomainEvent>
{
    private readonly ILogger<BaseQuestionDeletedEventHandler> _logger;

    public BaseQuestionDeletedEventHandler(ILogger<BaseQuestionDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(BaseQuestionDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de pregunta base
            _logger.LogInformation("Base question deleted: ID {QuestionId}", 
                notification.Id);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar si la pregunta se usaba en sesiones activas
            // - Actualizar estadísticas
            // - Registrar en sistemas de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("BaseQuestionDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing BaseQuestionDeletedDomainEvent for ID {QuestionId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}