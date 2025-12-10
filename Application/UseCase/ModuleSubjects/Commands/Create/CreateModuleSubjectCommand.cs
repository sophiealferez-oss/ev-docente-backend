using ErrorOr;

namespace Application.UseCase.ModuleSubjects.Commands.Create;

public record CreateModuleSubjectCommand(
    Guid SubjectId,
    Guid ModuleId,
    int SubjectNumber
) : IRequest<ErrorOr<Guid>>;