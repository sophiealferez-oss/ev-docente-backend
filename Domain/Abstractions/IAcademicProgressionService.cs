using Domain.Entities.EvaluationSessions;
using Domain.Entities.Students;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.Modules;
using Domain.Entities.Subjects;
using Domain.Entities.Cuts;
using ErrorOr;
using Domain.Entities.ModuleSubjects;

namespace Domain.Abstractions;

public interface IAcademicProgressionService
{
    Task<ErrorOr<EvaluationSession>> GetOrCreateNextEvaluationSession(
        StudentId studentId,
        EvaluationSession completedSession);

    Task<bool> HasCompletedEvaluation(
        StudentId studentId,
        ProgramId programId,
        PeriodId periodId,
        ModuleId moduleId,
        ModuleSubjectId moduleSubjectId,
        CutId cutId);
}

