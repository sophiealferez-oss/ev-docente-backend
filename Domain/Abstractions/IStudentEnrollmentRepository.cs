
using System.Threading;
using Domain.Entities.StudentEnrollments;

namespace Domain.Abstractions;

public interface IStudentEnrollmentRepository : IRepository<StudentEnrollment, StudentEnrollmentId>
{
    Task<StudentEnrollment?> GetById(StudentEnrollmentId id);
    Task<IReadOnlyList<StudentEnrollment>> GetActiveBySubjectAndShift(
        Domain.Entities.Subjects.SubjectId subjectId,
        Domain.Entities.Shifts.ShiftId shiftId,
        CancellationToken cancellationToken = default);
    Task<bool> HasDuplicateEnrollment(
        Domain.Entities.Students.StudentId studentId,
        Domain.Entities.Programs.ProgramId programId,
        Domain.Entities.Periods.PeriodId periodId,
        Domain.Entities.Modules.ModuleId moduleId,
        Domain.Entities.Subjects.SubjectId? subjectId,
        CancellationToken cancellationToken = default);
}
