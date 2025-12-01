using Application.Abstractions.Messaging;

namespace Application.UseCase.Evaluations.Queries.CheckAvailability;

public record CheckEvaluationAvailabilityQuery(
    Guid StudentId,
    Guid CutId
) : IQuery<CheckEvaluationAvailabilityResponse>;

public record CheckEvaluationAvailabilityResponse(
    bool IsAvailable,
    DateTime? ScheduledDateTime,
    string? Message
);

