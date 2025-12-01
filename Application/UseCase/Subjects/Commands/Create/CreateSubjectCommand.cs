namespace Application.UseCase.Subjects.Commands.Create;

public record CreateSubjectCommand(
    Guid ModuleId,
    int SubjectNumber,
    string? Name
) : IRequest<ErrorOr<Guid>>;
