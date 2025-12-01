namespace Application.UseCase.Subjects.Commands.Delete;

public record DeleteSubjectCommand(
    Guid Id
) : IRequest<ErrorOr<Unit>>;
