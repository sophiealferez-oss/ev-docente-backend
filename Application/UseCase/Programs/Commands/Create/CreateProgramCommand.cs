namespace Application.UseCase.Programs.Commands.Create;

public record CreateProgramCommand(
    Guid ProgramTypeId,
    string Name,
    int TotalPeriods
) : IRequest<ErrorOr<Guid>>;
