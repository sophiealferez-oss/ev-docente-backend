
using Domain.DomainEvents.CustomQuestionAnswer;
using Microsoft.Extensions.Logging;
using MediatR;

namespace Application.UseCase.CustomQuestionAnswers.Events;

public class CustomQuestionAnswerDeletedEventHandler : INotificationHandler<CustomQuestionAnswerDeletedDomainEvent>
{
    private readonly ILogger<CustomQuestionAnswerDeletedEventHandler> _logger;

    public CustomQuestionAnswerDeletedEventHandler(ILogger<CustomQuestionAnswerDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(CustomQuestionAnswerDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        // Log important information about the deletion
        _logger.LogInformation("CustomQuestionAnswer with ID {CustomQuestionAnswerId} was deleted",
            notification.CustomQuestionAnswerId);

        // Additional logic could be added here, such as:
        // - Sending notifications to relevant parties
        // - Updating related statistics or metrics
        // - Cleaning up related data if necessary
        // - Updating cache entries

        return Task.CompletedTask;
    }
}
