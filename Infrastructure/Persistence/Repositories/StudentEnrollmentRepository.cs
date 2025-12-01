using System.Threading;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.Shifts;
using Domain.Entities.Subjects;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class StudentEnrollmentRepository : Repository<StudentEnrollment, StudentEnrollmentId>, IStudentEnrollmentRepository
{
    public StudentEnrollmentRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<StudentEnrollment?> GetById(StudentEnrollmentId id)
    {
        var spec = new BaseSpecification<StudentEnrollment>(se => se.Id == id);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<IReadOnlyList<StudentEnrollment>> GetActiveBySubjectAndShift(
        SubjectId subjectId,
        ShiftId shiftId,
        CancellationToken cancellationToken = default)
    {
        return await DbContext.StudentEnrollments
            .Include(se => se.Student)
            .Where(se =>
                !se.IsDeleted &&
                se.SubjectId == subjectId &&
                se.Student.ShiftId == shiftId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasDuplicateEnrollment(
        Domain.Entities.Students.StudentId studentId,
        Domain.Entities.Programs.ProgramId programId,
        Domain.Entities.Periods.PeriodId periodId,
        Domain.Entities.Modules.ModuleId moduleId,
        Domain.Entities.Subjects.SubjectId? subjectId,
        CancellationToken cancellationToken = default)
    {
        return await DbContext.StudentEnrollments
            .AnyAsync(se =>
                se.StudentId == studentId &&
                se.ProgramId == programId &&
                se.PeriodId == periodId &&
                se.ModuleId == moduleId &&
                se.SubjectId == subjectId &&
                !se.IsDeleted,
                cancellationToken);
    }
}
