namespace Application.UseCase.Modules.Commands.Update;

public record UpdateModuleCommand(
    Guid Id,
    int ModuleNumber
) : IRequest<ErrorOr<Unit>>;
