using Domain.Entities.Cuts;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;
using Domain.Entities.Subjects;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.ModuleSubjects;

namespace Infrastructure.Persistence.Repositories;

public class CutRepository : Repository<Cut, CutId>, ICutRepository
{
    public CutRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<Cut?> GetById(CutId id)
    {
        var spec = new BaseSpecification<Cut>(c => c.Id == id);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<int> CountByModuleSubjectIdAsync(ModuleSubjectId moduleSubjectId)
    {
        return await DbContext.Set<Cut>().CountAsync(c => c.ModuleSubjectId == moduleSubjectId);
    }

    public async Task<Cut?> GetByModuleSubjectIdAndNumberAsync(ModuleSubjectId moduleSubjectId, int cutNumber)
    {
        var spec = new BaseSpecification<Cut>(c => c.ModuleSubjectId == moduleSubjectId && c.CutNumber == cutNumber);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<Cut?> GetActiveCutAsync(CancellationToken cancellationToken = default)
    {
        return await DbContext.Set<Cut>()
            .Where(c => !c.IsDeleted && c.Status == CutStatuses.Active)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Cut>> GetByModuleSubjectIdAsync(ModuleSubjectId moduleSubjectId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Set<Cut>()
            .Where(c => c.ModuleSubjectId == moduleSubjectId && !c.IsDeleted)
            .OrderBy(c => c.CutNumber)
            .ToListAsync(cancellationToken);
    }
}
