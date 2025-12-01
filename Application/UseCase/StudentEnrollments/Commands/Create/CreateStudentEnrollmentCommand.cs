using Application.Abstractions.Messaging;

namespace Application.UseCase.StudentEnrollments.Commands.Create;

public sealed record CreateStudentEnrollmentCommand(
    Guid StudentId,
    Guid ProgramId,
    Guid PeriodId,
    Guid ModuleId,
    Guid? SubjectId
) : ICommand<Guid>;
