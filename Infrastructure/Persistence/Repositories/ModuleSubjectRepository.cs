using Domain.Abstractions;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.Modules;
using Domain.Entities.Subjects;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Specifications;
using System.Linq.Expressions;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Primitives;

namespace Infrastructure.Persistence.Repositories;

public class ModuleSubjectRepository : Repository<ModuleSubject, ModuleSubjectId>, IModuleSubjectRepository
{
    public ModuleSubjectRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<ModuleSubject?> GetByModuleIdAndSubjectNumber(ModuleId moduleId, int subjectNumber, CancellationToken cancellationToken = default)
    {
        return await DbContext.ModuleSubjects
            .Include(ms => ms.Subject)
            .Include(ms => ms.Module)
            .FirstOrDefaultAsync(ms => ms.ModuleId == moduleId && ms.SubjectNumber == subjectNumber, cancellationToken);
    }

    public async Task<ModuleSubject?> GetByModuleIdAndSubjectNumberAndSubjectId(ModuleId moduleId, int subjectNumber, SubjectId subjectId, CancellationToken cancellationToken = default)
    {
        return await DbContext.ModuleSubjects
            .Include(ms => ms.Subject)
            .Include(ms => ms.Module)
            .FirstOrDefaultAsync(ms => ms.ModuleId == moduleId && ms.SubjectNumber == subjectNumber && ms.SubjectId == subjectId, cancellationToken);
    }

    public async Task<int> CountByModuleIdAsync(ModuleId moduleId, CancellationToken cancellationToken = default)
    {
        return await DbContext.ModuleSubjects
            .CountAsync(ms => ms.ModuleId == moduleId && !ms.IsDeleted, cancellationToken);
    }

    public async Task<int> CountUniqueSubjectsByModuleIdAsync(ModuleId moduleId, CancellationToken cancellationToken = default)
    {
        return await DbContext.ModuleSubjects
            .Where(ms => ms.ModuleId == moduleId && !ms.IsDeleted)
            .Select(ms => ms.SubjectId)
            .Distinct()
            .CountAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ModuleSubject>> GetByModuleIdAsync(ModuleId moduleId, CancellationToken cancellationToken = default)
    {
        return await DbContext.ModuleSubjects
            .Include(ms => ms.Subject)
            .Include(ms => ms.Module)
            .Where(ms => ms.ModuleId == moduleId && !ms.IsDeleted)
            .OrderBy(ms => ms.SubjectNumber)
            .ToListAsync(cancellationToken);
    }
}
