namespace Application.UseCase.Professors.Commands.Delete;

public record DeleteProfessorCommand(
    Guid Id
) : IRequest<ErrorOr<Unit>>;
