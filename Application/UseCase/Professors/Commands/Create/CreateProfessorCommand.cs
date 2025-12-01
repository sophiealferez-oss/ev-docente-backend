namespace Application.UseCase.Professors.Commands.Create;

public record CreateProfessorCommand(
    Guid? ShiftId,
    string? FullName,
    string Document
) : IRequest<ErrorOr<Guid>>;
