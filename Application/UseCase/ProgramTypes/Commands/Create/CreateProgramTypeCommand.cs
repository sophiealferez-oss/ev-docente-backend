
namespace Application.UseCase.ProgramTypes.Commands.Create;

public record CreateProgramTypeCommand(
    string Code
) : IRequest<ErrorOr<Guid>>;
