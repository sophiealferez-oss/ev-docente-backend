using Domain.Entities.CutSummaries;
using Domain.Entities.Cuts;
using Domain.Entities.Professors;
using Domain.Entities.Subjects;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.ModuleSubjects;

namespace Domain.Abstractions;

public interface ICutSummaryRepository : IRepository<CutSummary, CutSummaryId>
{
    Task<CutSummary?> GetByCutAndProfessorAsync(
        CutId cutId,
        ProfessorId professorId,
        ModuleSubjectId moduleSubjectId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsForCutAsync(
        CutId cutId,
        ProfessorId professorId,
        ModuleSubjectId moduleSubjectId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CancellationToken cancellationToken = default);

    Task<CutSummary?> GetByCutAsync(
        CutId cutId,
        CancellationToken cancellationToken = default);

    Task<List<CutSummary>> GetByProfessorSubjectModuleProgramPeriodAsync(
        ProfessorId professorId,
        ModuleSubjectId moduleSubjectId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CancellationToken cancellationToken = default);
}

