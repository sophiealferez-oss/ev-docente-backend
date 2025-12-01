namespace Application.UseCase.Students.Commands.Delete;

public record DeleteStudentCommand(
    Guid Id
) : IRequest<ErrorOr<Unit>>;
