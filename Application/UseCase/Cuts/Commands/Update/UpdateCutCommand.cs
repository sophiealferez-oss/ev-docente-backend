namespace Application.UseCase.Cuts.Commands.Update;

public record UpdateCutCommand(
    Guid Id,
    int CutNumber
) : IRequest<ErrorOr<Unit>>;
