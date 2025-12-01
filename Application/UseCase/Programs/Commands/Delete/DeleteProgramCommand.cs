namespace Application.UseCase.Programs.Commands.Delete;

public record DeleteProgramCommand(
    Guid Id
) : IRequest<ErrorOr<Unit>>;
