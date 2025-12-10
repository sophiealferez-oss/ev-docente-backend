using ErrorOr;

namespace Application.UseCase.ModuleSubjects.Commands.Update;

public record UpdateModuleSubjectCommand(
    Guid Id,
    int SubjectNumber
) : IRequest<ErrorOr<Unit>>;