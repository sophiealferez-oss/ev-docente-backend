namespace Application.UseCase.Shifts.Commands.Update;

public record UpdateShiftCommand(
    Guid Id,
    string Name
) : IRequest<ErrorOr<Unit>>;
