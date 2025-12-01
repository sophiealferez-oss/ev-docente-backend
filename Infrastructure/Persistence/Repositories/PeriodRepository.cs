using Domain.Entities.Periods;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;

namespace Infrastructure.Persistence.Repositories;

public class PeriodRepository : Repository<Period, PeriodId>, IPeriodRepository
{
    public PeriodRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<Period?> GetById(PeriodId id)
    {
        var spec = new BaseSpecification<Period>(p => p.Id == id);
        return await FirstOrDefaultAsync(spec);
    }
}

