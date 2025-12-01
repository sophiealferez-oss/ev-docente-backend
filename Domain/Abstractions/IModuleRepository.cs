
using Domain.Entities.Modules;
using Domain.Entities.Periods;

namespace Domain.Abstractions;

public interface IModuleRepository : IRepository<Module, ModuleId>
{
    Task<Module?> GetById(ModuleId id);
    Task<int> CountByPeriodIdAsync(PeriodId periodId);
    Task<Module?> GetByPeriodIdAndNumber(PeriodId periodId, int moduleNumber);
}
