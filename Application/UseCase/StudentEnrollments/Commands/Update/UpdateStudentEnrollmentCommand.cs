using MediatR;
using ErrorOr;
using Domain.Entities.ModuleSubjects;

namespace Application.UseCase.StudentEnrollments.Commands.Update;

public record UpdateStudentEnrollmentCommand(
    Guid Id,
    Guid StudentId,
    Guid ProgramId,
    Guid PeriodId,
    Guid ModuleId,
    Guid StudentShiftId,
    Guid? ModuleSubjectId
) : IRequest<ErrorOr<Unit>>;
