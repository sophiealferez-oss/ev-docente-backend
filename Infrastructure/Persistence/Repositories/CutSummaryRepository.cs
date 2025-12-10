using Domain.Abstractions;
using Domain.Entities.CutSummaries;
using Domain.Entities.Cuts;
using Domain.Entities.Professors;
using Domain.Entities.Subjects;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Infrastructure.Persistence.Repositories.Common;
using Microsoft.EntityFrameworkCore;
using Domain.Specifications;
using Domain.Entities.ModuleSubjects;

namespace Infrastructure.Persistence.Repositories;

internal sealed class CutSummaryRepository : Repository<CutSummary, CutSummaryId>, ICutSummaryRepository
{
    public CutSummaryRepository(EvaluacionDocenteDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<CutSummary?> GetByCutAndProfessorAsync(
        CutId cutId,
        ProfessorId professorId,
        ModuleSubjectId moduleSubjectId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CancellationToken cancellationToken = default)
    {
        var spec = new BaseSpecification<CutSummary>(cs =>
            cs.CutId == cutId &&
            cs.ProfessorId == professorId &&
            cs.ModuleSubjectId == moduleSubjectId &&
            cs.ModuleId == moduleId &&
            cs.ProgramId == programId &&
            cs.PeriodId == periodId);

        return await FirstOrDefaultAsync(spec, cancellationToken);
    }

    public async Task<bool> ExistsForCutAsync(
        CutId cutId,
        ProfessorId professorId,
        ModuleSubjectId moduleSubjectId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CancellationToken cancellationToken = default)
    {
        var spec = new BaseSpecification<CutSummary>(cs =>
            cs.CutId == cutId &&
            cs.ProfessorId == professorId &&
            cs.ModuleSubjectId == moduleSubjectId &&
            cs.ModuleId == moduleId &&
            cs.ProgramId == programId &&
            cs.PeriodId == periodId);

        var count = await CountAsync(spec, cancellationToken);
        return count > 0;
    }

    public async Task<CutSummary?> GetByCutAsync(
        CutId cutId,
        CancellationToken cancellationToken = default)
    {
        var spec = new BaseSpecification<CutSummary>(cs => cs.CutId == cutId);
        return await FirstOrDefaultAsync(spec, cancellationToken);
    }

    public async Task<List<CutSummary>> GetByProfessorSubjectModuleProgramPeriodAsync(
        ProfessorId professorId,
        ModuleSubjectId moduleSubjectId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CancellationToken cancellationToken = default)
    {
        var spec = new BaseSpecification<CutSummary>(cs =>
            cs.ProfessorId == professorId &&
            cs.ModuleSubjectId == moduleSubjectId &&
            cs.ModuleId == moduleId &&
            cs.ProgramId == programId &&
            cs.PeriodId == periodId);

        return await FindAsync(spec, cancellationToken);
    }
}











