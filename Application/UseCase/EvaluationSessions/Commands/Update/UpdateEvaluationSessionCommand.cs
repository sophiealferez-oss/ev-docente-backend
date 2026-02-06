namespace Application.UseCase.EvaluationSessions.Commands.Update;

public record UpdateEvaluationSessionCommand(
    Guid Id,
    string Status,
    DateTime? ScheduledDateTime = null,
    DateTime? ScheduleExpiresAt = null
) : IRequest<ErrorOr<Unit>>;
