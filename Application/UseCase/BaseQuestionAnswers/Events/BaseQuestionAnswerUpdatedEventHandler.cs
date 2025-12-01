
using Domain.DomainEvents.BaseQuestionAnswer;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.BaseQuestionAnswers.Events;

public class BaseQuestionAnswerUpdatedEventHandler : INotificationHandler<BaseQuestionAnswerUpdatedDomainEvent>
{
    private readonly ILogger<BaseQuestionAnswerUpdatedEventHandler> _logger;

    public BaseQuestionAnswerUpdatedEventHandler(ILogger<BaseQuestionAnswerUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(BaseQuestionAnswerUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // Registrar métricas de actualización
            _logger.LogInformation("BaseQuestionAnswer with ID {BaseQuestionAnswerId} was updated",
                notification.BaseQuestionAnswerId);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar si la actualización afecta el flujo de evaluación
            // - Actualizar estadísticas de la sesión
            // - Registrar auditoría de cambios

            stopwatch.Stop();
            _logger.LogInformation("BaseQuestionAnswerUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);

            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing BaseQuestionAnswerUpdatedDomainEvent for ID {BaseQuestionAnswerId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}
