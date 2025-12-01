namespace Application.UseCase.Modules.Commands.Delete;

public record DeleteModuleCommand(Guid Id) : IRequest<ErrorOr<Unit>>;
