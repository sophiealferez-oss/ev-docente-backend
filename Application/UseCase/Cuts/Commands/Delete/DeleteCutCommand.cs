namespace Application.UseCase.Cuts.Commands.Delete;

public record DeleteCutCommand(Guid Id) : IRequest<ErrorOr<Unit>>;
