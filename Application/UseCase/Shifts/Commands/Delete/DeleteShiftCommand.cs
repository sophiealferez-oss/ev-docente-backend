namespace Application.UseCase.Shifts.Commands.Delete;

public record DeleteShiftCommand(
    Guid Id
) : IRequest<ErrorOr<Unit>>;
