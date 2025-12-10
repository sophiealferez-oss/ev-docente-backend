namespace Application.UseCase.Subjects.Commands.Update;

public record UpdateSubjectCommand(
    Guid Id,
    string? Name
) : IRequest<ErrorOr<Unit>>;
