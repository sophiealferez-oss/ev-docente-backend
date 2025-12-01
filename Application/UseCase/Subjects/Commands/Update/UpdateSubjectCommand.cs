namespace Application.UseCase.Subjects.Commands.Update;

public record UpdateSubjectCommand(
    Guid Id,
    int SubjectNumber,
    string? Name
) : IRequest<ErrorOr<Unit>>;
