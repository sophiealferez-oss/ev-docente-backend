using ErrorOr;

namespace Application.UseCase.ModuleSubjects.Commands.Delete;

public record DeleteModuleSubjectCommand(
    Guid Id
) : IRequest<ErrorOr<Unit>>;