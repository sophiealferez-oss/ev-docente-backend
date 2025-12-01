namespace Application.UseCase.ProfessorSubjects.Commands.Create;

public record CreateProfessorSubjectCommand(
    Guid ProfessorId,
    Guid SubjectId
) : IRequest<ErrorOr<Guid>>;
