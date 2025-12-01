namespace Application.UseCase.Professors.Commands.Update;

public record UpdateProfessorCommand(
    Guid Id,
    Guid? ShiftId,
    string? FullName,
    string Document
) : IRequest<ErrorOr<Unit>>;
