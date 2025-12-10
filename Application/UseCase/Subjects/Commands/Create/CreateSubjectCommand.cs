namespace Application.UseCase.Subjects.Commands.Create;

public record CreateSubjectCommand(
    Guid ModuleId,
    string? Name
) : IRequest<ErrorOr<Guid>>;
