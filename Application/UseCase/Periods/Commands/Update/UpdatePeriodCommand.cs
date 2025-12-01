namespace Application.UseCase.Periods.Commands.Update;

public record UpdatePeriodCommand(
    Guid Id,
    int PeriodNumber
) : IRequest<ErrorOr<Unit>>;
