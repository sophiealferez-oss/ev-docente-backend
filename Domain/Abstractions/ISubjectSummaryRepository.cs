using Domain.Entities.SubjectSummaries;
using Domain.Entities.Subjects;
using Domain.Entities.Professors;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;

namespace Domain.Abstractions;

public interface ISubjectSummaryRepository : IRepository<SubjectSummary, SubjectSummaryId>
{
    Task<SubjectSummary?> GetBySubjectAndProfessorAsync(
        SubjectId subjectId,
        ProfessorId professorId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsForSubjectAsync(
        SubjectId subjectId,
        ProfessorId professorId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CancellationToken cancellationToken = default);
}

