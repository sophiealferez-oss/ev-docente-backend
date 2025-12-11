using System.Threading;
using Domain.Abstractions;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Students;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.Modules;
using Domain.Entities.Subjects;
using Domain.Entities.Cuts;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.ProfessorSubjects;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;
using static Domain.Entities.EvaluationSessions.EvaluationSessionStatus;
using Domain.Entities.ModuleSubjects;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Repositories;

internal sealed class EvaluationSessionRepository : Repository<EvaluationSession, EvaluationSessionId>, IEvaluationSessionRepository
{
    public EvaluationSessionRepository(EvaluacionDocenteDbContext dbContext) : base(dbContext)
    {
    }

    public new async Task<EvaluationSession?> GetByIdAsync(EvaluationSessionId id, CancellationToken cancellationToken = default)
    {
        return await DbContext.Set<EvaluationSession>()
            .AsSplitQuery()
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.Student)
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.Module)
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.ModuleSubject!)
                    .ThenInclude(ms => ms.Subject)
            .Include(es => es.ProfessorSubject)
                .ThenInclude(ps => ps.Professor)
            .Include(es => es.ModuleSubject!)
                .ThenInclude(ms => ms.Subject)
            .Include(es => es.Cut)
            .FirstOrDefaultAsync(es => es.Id == id, cancellationToken);
    }

    public async Task<EvaluationSession?> GetByStudentAndAcademicContext(
        StudentId studentId,
        ProgramId programId,
        PeriodId periodId,
        ModuleId moduleId,
        ModuleSubjectId moduleSubjectId,
        CutId cutId)
    {
        var spec = new BaseSpecification<EvaluationSession>(es =>
            es.StudentEnrollment.StudentId == studentId &&
            es.StudentEnrollment.ProgramId == programId &&
            es.StudentEnrollment.PeriodId == periodId &&
            es.StudentEnrollment.ModuleId == moduleId &&
            es.StudentEnrollment.ModuleSubjectId == moduleSubjectId &&
            es.CutId == cutId &&
            !es.IsDeleted);

        spec.AddInclude(es => es.StudentEnrollment);
        spec.AddInclude(es => es.ProfessorSubject);

        return await FirstOrDefaultAsync(spec);
    }

    public async Task<IEnumerable<EvaluationSession>> GetScheduledSessions(DateTime? fromDate = null)
    {
        var query = DbContext.Set<EvaluationSession>()
            .AsSplitQuery()
            .Where(es => es.ScheduledDateTime != null && !es.IsDeleted);

        if (fromDate.HasValue)
        {
            query = query.Where(es => es.ScheduledDateTime >= fromDate.Value);
        }

        return await query
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.Student)
            .Include(es => es.ProfessorSubject)
                .ThenInclude(ps => ps.Professor)
            .Include(es => es.Cut)
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.ModuleSubject!)
                    .ThenInclude(ms => ms.Subject)
            .ToListAsync();
    }

    public async Task<EvaluationSession?> GetCurrentSessionForStudent(StudentId studentId)
    {
        var now = DateTime.UtcNow;
        
        // Use direct query with all includes to ensure relationships are loaded
        // Priorizar sesiones IN_PROGRESS, luego SCHEDULED que estén dentro de su ventana de tiempo
        return await DbContext.Set<EvaluationSession>()
            .AsSplitQuery()
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.Student)
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.ModuleSubject!)
                    .ThenInclude(ms => ms.Subject)
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.Module)
            .Include(es => es.ProfessorSubject)
                .ThenInclude(ps => ps.Professor)
            .Include(es => es.Cut)
            .Include(es => es.ModuleSubject!)
                .ThenInclude(ms => ms.Subject)
            .Where(es => es.StudentEnrollment.StudentId == studentId &&
                        !es.IsDeleted &&
                        (es.Status == InProgress || es.Status == Scheduled) &&
                        // Filtrar solo sesiones dentro de su ventana de tiempo
                        (es.ScheduledDateTime == null || es.ScheduledDateTime <= now) &&
                        (es.ScheduleExpiresAt == null || es.ScheduleExpiresAt >= now))
            // Priorizar: 1) IN_PROGRESS, 2) más reciente
            .OrderBy(es => es.Status == InProgress ? 0 : 1)
            .ThenByDescending(es => es.RegisteredAt)
            .FirstOrDefaultAsync();
    }

    public async Task<EvaluationSession?> GetByStudentEnrollmentAndCut(
        StudentEnrollmentId studentEnrollmentId,
        CutId cutId,
        CancellationToken cancellationToken = default)
    {
        var spec = new BaseSpecification<EvaluationSession>(es =>
            es.StudentEnrollmentId == studentEnrollmentId &&
            es.CutId == cutId &&
            !es.IsDeleted);

        return await FirstOrDefaultAsync(spec, cancellationToken);
    }

    public async Task<IReadOnlyList<EvaluationSession>> GetByCutId(
        CutId cutId,
        CancellationToken cancellationToken = default)
    {
        // Usar AsSplitQuery() para dividir la query en múltiples queries más eficientes
        // Esto evita el problema de cartesian explosion con múltiples includes
        return await DbContext.EvaluationSessions
            .AsSplitQuery()
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.Student)
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.Program)
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.Period)
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.Module)
            .Include(es => es.StudentEnrollment)
                .ThenInclude(se => se.ModuleSubject!)
                    .ThenInclude(ms => ms.Subject)
            .Include(es => es.ProfessorSubject)
                .ThenInclude(ps => ps.Professor)
            .Include(es => es.Cut)
            .Include(es => es.BaseQuestionAnswers)
                .ThenInclude(bqa => bqa.BaseQuestion)
            .Include(es => es.CustomQuestionAnswers)
            .Where(es => es.CutId == cutId && !es.IsDeleted)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EvaluationSession>> GetSessionsByCutAndStudentIds(
        CutId cutId,
        IEnumerable<StudentId> studentIds,
        CancellationToken cancellationToken = default)
    {
        return await DbContext.EvaluationSessions
            .Include(es => es.StudentEnrollment)
            .Include(es => es.ProfessorSubject)
            .Include(es => es.Cut)
            .Where(es => es.CutId == cutId &&
                         studentIds.Contains(es.StudentEnrollment.StudentId) &&
                         !es.IsDeleted)
            .ToListAsync(cancellationToken);
    }
}
