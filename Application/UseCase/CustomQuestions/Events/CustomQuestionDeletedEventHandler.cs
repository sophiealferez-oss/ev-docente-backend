using Domain.DomainEvents.CustomQuestion;
using Microsoft.Extensions.Logging;
using MediatR;

namespace Application.UseCase.CustomQuestions.Events;

public class CustomQuestionDeletedEventHandler : INotificationHandler<CustomQuestionDeletedDomainEvent>
{
    private readonly ILogger<CustomQuestionDeletedEventHandler> _logger;

    public CustomQuestionDeletedEventHandler(ILogger<CustomQuestionDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(CustomQuestionDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        // Log important information about the deletion
        _logger.LogInformation("CustomQuestion with ID {CustomQuestionId} was deleted", 
            notification.CustomQuestionId);

        // Additional logic could be added here, such as:
        // - Sending notifications to relevant parties
        // - Updating related statistics or metrics
        // - Cleaning up related data if necessary
        // - Updating cache entries

        return Task.CompletedTask;
    }
}