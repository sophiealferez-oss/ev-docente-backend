namespace Application.UseCase.Periods.Commands.Delete;

public record DeletePeriodCommand(Guid Id) : IRequest<ErrorOr<Unit>>;
