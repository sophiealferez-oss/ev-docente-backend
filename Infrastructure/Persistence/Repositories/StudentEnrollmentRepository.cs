using System.Threading;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.Shifts;
using Domain.Entities.Subjects;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.ModuleSubjects;

namespace Infrastructure.Persistence.Repositories;

public class StudentEnrollmentRepository : Repository<StudentEnrollment, StudentEnrollmentId>, IStudentEnrollmentRepository
{
    public StudentEnrollmentRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<StudentEnrollment?> GetById(StudentEnrollmentId id)
    {
        var spec = new BaseSpecification<StudentEnrollment>(se => se.Id == id);
        spec.AddInclude(se => se.StudentShift);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<IReadOnlyList<StudentEnrollment>> GetActiveBySubjectAndShift(
        ModuleSubjectId moduleSubjectId,
        ShiftId shiftId,
        CancellationToken cancellationToken = default)
    {
        return await DbContext.StudentEnrollments
            .Include(se => se.Student)
            .Include(se => se.StudentShift)
            .Where(se =>
                !se.IsDeleted &&
                se.ModuleSubjectId == moduleSubjectId &&
                se.StudentShift.ShiftId == shiftId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasDuplicateEnrollment(
        Domain.Entities.Students.StudentId studentId,
        Domain.Entities.Programs.ProgramId programId,
        Domain.Entities.Periods.PeriodId periodId,
        Domain.Entities.Modules.ModuleId moduleId,
        ModuleSubjectId? moduleSubjectId,
        CancellationToken cancellationToken = default)
    {
        return await DbContext.StudentEnrollments
            .AnyAsync(se =>
                se.StudentId == studentId &&
                se.ProgramId == programId &&
                se.PeriodId == periodId &&
                se.ModuleId == moduleId &&
                se.ModuleSubjectId == moduleSubjectId &&
                !se.IsDeleted,
                cancellationToken);
    }
}
