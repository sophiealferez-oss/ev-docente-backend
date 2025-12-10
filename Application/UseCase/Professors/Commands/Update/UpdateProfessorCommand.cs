namespace Application.UseCase.Professors.Commands.Update;

public record UpdateProfessorCommand(
    Guid Id,
    string? FullName,
    string Document
) : IRequest<ErrorOr<Unit>>;
