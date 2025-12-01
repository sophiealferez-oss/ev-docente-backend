namespace Application.UseCase.ProfessorSubjects.Commands.Delete;

public record DeleteProfessorSubjectCommand(
    Guid Id
) : IRequest<ErrorOr<Unit>>;
