namespace Application.UseCase.EvaluationSessions.Commands.Delete;

public record DeleteEvaluationSessionCommand(Guid Id) : IRequest<ErrorOr<Unit>>;
