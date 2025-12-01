using Domain.Entities.Cuts;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;
using Domain.Entities.Subjects;
using Microsoft.EntityFrameworkCore;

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

    public async Task<int> CountBySubjectIdAsync(SubjectId subjectId)
    {
        return await DbContext.Set<Cut>().CountAsync(c => c.SubjectId == subjectId);
    }

    public async Task<Cut?> GetBySubjectIdAndNumberAsync(SubjectId subjectId, int cutNumber)
    {
        var spec = new BaseSpecification<Cut>(c => c.SubjectId == subjectId && c.CutNumber == cutNumber);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<Cut?> GetActiveCutAsync(CancellationToken cancellationToken = default)
    {
        return await DbContext.Set<Cut>()
            .Where(c => !c.IsDeleted && c.Status == CutStatuses.Active)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Cut>> GetBySubjectIdAsync(SubjectId subjectId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Set<Cut>()
            .Where(c => c.SubjectId == subjectId && !c.IsDeleted)
            .OrderBy(c => c.CutNumber)
            .ToListAsync(cancellationToken);
    }
}
