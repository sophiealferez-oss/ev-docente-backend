using Domain.DomainEvents.BaseQuestionAnswer;
using Microsoft.Extensions.Logging;
using MediatR;

namespace Application.UseCase.BaseQuestionAnswers.Events;

public class BaseQuestionAnswerDeletedEventHandler : INotificationHandler<BaseQuestionAnswerDeletedDomainEvent>
{
    private readonly ILogger<BaseQuestionAnswerDeletedEventHandler> _logger;

    public BaseQuestionAnswerDeletedEventHandler(ILogger<BaseQuestionAnswerDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(BaseQuestionAnswerDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        // Log important information about the deletion
        _logger.LogInformation("BaseQuestionAnswer with ID {BaseQuestionAnswerId} was deleted",
            notification.BaseQuestionAnswerId);

        // Additional logic could be added here, such as:
        // - Sending notifications to relevant parties
        // - Updating related statistics or metrics
        // - Cleaning up related data if necessary
        // - Updating cache entries

        return Task.CompletedTask;
    }
}
