namespace Application.UseCase.Programs.Commands.Update;

public record UpdateProgramCommand(
    Guid Id,
    Guid ProgramTypeId,
    string Name,
    int TotalPeriods
) : IRequest<ErrorOr<Unit>>;
