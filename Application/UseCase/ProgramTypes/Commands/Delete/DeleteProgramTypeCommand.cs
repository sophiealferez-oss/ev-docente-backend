namespace Application.UseCase.ProgramTypes.Commands.Delete;

public record DeleteProgramTypeCommand(
    Guid Id
) : IRequest<ErrorOr<Unit>>;
