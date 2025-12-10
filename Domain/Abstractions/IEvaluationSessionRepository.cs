using Domain.Entities.EvaluationSessions;
using Domain.Entities.ModuleSubjects;

namespace Domain.Abstractions;

public interface IEvaluationSessionRepository : IRepository<EvaluationSession, EvaluationSessionId>
{
    public new Task<EvaluationSession?> GetByIdAsync(EvaluationSessionId id, CancellationToken cancellationToken = default);
    Task<EvaluationSession?> GetByStudentAndAcademicContext(
        Domain.Entities.Students.StudentId studentId,
        Domain.Entities.Programs.ProgramId programId,
        Domain.Entities.Periods.PeriodId periodId,
        Domain.Entities.Modules.ModuleId moduleId,
        ModuleSubjectId moduleSubjectId,
        Domain.Entities.Cuts.CutId cutId);
    Task<IEnumerable<EvaluationSession>> GetScheduledSessions(DateTime? fromDate = null);
    Task<EvaluationSession?> GetCurrentSessionForStudent(Domain.Entities.Students.StudentId studentId);
    Task<EvaluationSession?> GetByStudentEnrollmentAndCut(
        Domain.Entities.StudentEnrollments.StudentEnrollmentId studentEnrollmentId,
        Domain.Entities.Cuts.CutId cutId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EvaluationSession>> GetByCutId(
        Domain.Entities.Cuts.CutId cutId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EvaluationSession>> GetSessionsByCutAndStudentIds(
        Domain.Entities.Cuts.CutId cutId,
        IEnumerable<Domain.Entities.Students.StudentId> studentIds,
        CancellationToken cancellationToken = default);
}
