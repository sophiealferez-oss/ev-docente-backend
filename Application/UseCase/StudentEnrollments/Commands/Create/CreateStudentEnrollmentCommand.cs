using Application.Abstractions.Messaging;
using Domain.Entities.ModuleSubjects;

namespace Application.UseCase.StudentEnrollments.Commands.Create;

public sealed record CreateStudentEnrollmentCommand(
    Guid StudentId,
    Guid ProgramId,
    Guid PeriodId,
    Guid ModuleId,
    Guid StudentShiftId,
    Guid? ModuleSubjectId
) : ICommand<Guid>;
