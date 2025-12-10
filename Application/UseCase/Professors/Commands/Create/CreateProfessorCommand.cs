namespace Application.UseCase.Professors.Commands.Create;

public record CreateProfessorCommand(
    string? FullName,
    string Document
) : IRequest<ErrorOr<Guid>>;
