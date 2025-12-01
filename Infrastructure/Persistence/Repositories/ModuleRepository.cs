using Domain.Entities.Modules;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;
using Domain.Entities.Periods;

namespace Infrastructure.Persistence.Repositories;

public class ModuleRepository : Repository<Module, ModuleId>, IModuleRepository
{
    public ModuleRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<Module?> GetById(ModuleId id)
    {
        var spec = new BaseSpecification<Module>(m => m.Id == id);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<int> CountByPeriodIdAsync(PeriodId periodId)
    {
        return await DbContext.Set<Module>().CountAsync(m => m.PeriodId == periodId);
    }

    public async Task<Module?> GetByPeriodIdAndNumber(PeriodId periodId, int moduleNumber)
    {
        var spec = new BaseSpecification<Module>(m => m.PeriodId == periodId && m.ModuleNumber == moduleNumber);
        return await FirstOrDefaultAsync(spec);
    }
}

