namespace Application.UseCase.Professors.Commands.Create;

public record CreateProfessorCommand(
    string? FullName,
    string Document,
    string? Email = null
) : IRequest<ErrorOr<Guid>>;
