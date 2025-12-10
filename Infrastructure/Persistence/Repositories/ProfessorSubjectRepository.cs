using System.Threading;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.Professors;
using Domain.Entities.ModuleSubjects;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ProfessorSubjectRepository : Repository<ProfessorSubject, ProfessorSubjectId>, IProfessorSubjectRepository
{
    public ProfessorSubjectRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<ProfessorSubject?> GetById(ProfessorSubjectId id)
    {
        var spec = new BaseSpecification<ProfessorSubject>(ps => ps.Id == id);
        return await DbContext.ProfessorSubjects
            .Include(ps => ps.ModuleSubject)
            .FirstOrDefaultAsync(spec.Criteria);
    }

    public async Task<ProfessorSubject?> GetByProfessorIdAndModuleSubjectId(ProfessorId professorId, ModuleSubjectId moduleSubjectId)
    {
        var spec = new BaseSpecification<ProfessorSubject>(ps => ps.ProfessorId == professorId && ps.ModuleSubjectId == moduleSubjectId);
        return await DbContext.ProfessorSubjects
            .Include(ps => ps.ModuleSubject)
            .FirstOrDefaultAsync(spec.Criteria);
    }

    public async Task<ProfessorSubject?> GetActiveByModuleSubjectId(ModuleSubjectId moduleSubjectId, CancellationToken cancellationToken = default)
    {
        return await DbContext.ProfessorSubjects
            .Include(ps => ps.Professor)
            .Include(ps => ps.ModuleSubject)
            .Where(ps => !ps.IsDeleted && ps.ModuleSubjectId == moduleSubjectId)
            .OrderBy(ps => ps.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CountActiveByProfessorIdAndModuleSubjectId(ProfessorId professorId, ModuleSubjectId moduleSubjectId, CancellationToken cancellationToken = default)
    {
        return await DbContext.ProfessorSubjects
            .Where(ps => !ps.IsDeleted && ps.ProfessorId == professorId && ps.ModuleSubjectId == moduleSubjectId)
            .CountAsync(cancellationToken);
    }
}
