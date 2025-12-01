namespace Application.UseCase.EvaluationSessions.Commands.Update;

public record UpdateEvaluationSessionCommand(
    Guid Id,
    string Status
) : IRequest<ErrorOr<Unit>>;
