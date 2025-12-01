namespace Application.UseCase.Periods.Commands.Create;

public record CreatePeriodCommand(
    Guid ProgramId,
    int PeriodNumber
) : IRequest<ErrorOr<Guid>>;
