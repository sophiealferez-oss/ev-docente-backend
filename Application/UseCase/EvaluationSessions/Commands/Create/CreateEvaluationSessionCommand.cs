using Application.Abstractions.Messaging;

namespace Application.UseCase.EvaluationSessions.Commands.Create;

public record CreateEvaluationSessionCommand(
    Guid StudentEnrollmentId,
    Guid ProfessorSubjectId,
    Guid CutId
) : ICommand<Guid>;
