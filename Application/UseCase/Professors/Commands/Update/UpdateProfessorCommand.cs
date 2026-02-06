namespace Application.UseCase.Professors.Commands.Update;

public record UpdateProfessorCommand(
    Guid Id,
    string? FullName,
    string Document,
    string? Email = null
) : IRequest<ErrorOr<Unit>>;
