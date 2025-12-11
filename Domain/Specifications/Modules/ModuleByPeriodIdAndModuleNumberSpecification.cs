using Domain.Entities.Modules;
using Domain.Entities.Periods;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Domain.Specifications.Modules;

public class ModuleByPeriodIdAndModuleNumberSpecification : BaseSpecification<Module>
{
    public ModuleByPeriodIdAndModuleNumberSpecification(PeriodId periodId, int moduleNumber)
        : base(m => m.PeriodId == periodId && m.ModuleNumber == moduleNumber && !m.IsDeleted)
    {
    }
}
