using Domain.Entities.SubjectSummaries;
using Domain.Entities.Subjects;
using Domain.Entities.Professors;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.ModuleSubjects;

namespace Domain.Abstractions;

public interface ISubjectSummaryRepository : IRepository<SubjectSummary, SubjectSummaryId>
{
    Task<SubjectSummary?> GetBySubjectAndProfessorAsync(
        ModuleSubjectId moduleSubjectId,
        ProfessorId professorId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsForSubjectAsync(
        ModuleSubjectId moduleSubjectId,
        ProfessorId professorId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CancellationToken cancellationToken = default);
}

