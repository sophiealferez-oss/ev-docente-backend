using Domain.Abstractions;
using Domain.Entities.SubjectSummaries;
using Domain.Entities.Subjects;
using Domain.Entities.Professors;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;

namespace Infrastructure.Persistence.Repositories;

internal sealed class SubjectSummaryRepository : Repository<SubjectSummary, SubjectSummaryId>, ISubjectSummaryRepository
{
    public SubjectSummaryRepository(EvaluacionDocenteDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<SubjectSummary?> GetBySubjectAndProfessorAsync(
        SubjectId subjectId,
        ProfessorId professorId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CancellationToken cancellationToken = default)
    {
        var spec = new BaseSpecification<SubjectSummary>(ss =>
            ss.SubjectId == subjectId &&
            ss.ProfessorId == professorId &&
            ss.ModuleId == moduleId &&
            ss.ProgramId == programId &&
            ss.PeriodId == periodId);

        return await FirstOrDefaultAsync(spec, cancellationToken);
    }

    public async Task<bool> ExistsForSubjectAsync(
        SubjectId subjectId,
        ProfessorId professorId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CancellationToken cancellationToken = default)
    {
        var spec = new BaseSpecification<SubjectSummary>(ss =>
            ss.SubjectId == subjectId &&
            ss.ProfessorId == professorId &&
            ss.ModuleId == moduleId &&
            ss.ProgramId == programId &&
            ss.PeriodId == periodId);

        var count = await CountAsync(spec, cancellationToken);
        return count > 0;
    }
}











