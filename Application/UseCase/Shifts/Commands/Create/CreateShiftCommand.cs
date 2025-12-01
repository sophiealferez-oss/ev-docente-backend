namespace Application.UseCase.Shifts.Commands.Create;

public record CreateShiftCommand(
    string Name
) : IRequest<ErrorOr<Guid>>;
