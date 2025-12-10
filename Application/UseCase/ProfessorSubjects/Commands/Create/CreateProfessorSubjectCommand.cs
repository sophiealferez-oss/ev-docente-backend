namespace Application.UseCase.ProfessorSubjects.Commands.Create;

public record CreateProfessorSubjectCommand(
    Guid ProfessorId,
    Guid ModuleSubjectId
) : IRequest<ErrorOr<Guid>>;
