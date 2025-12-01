
using Domain.Entities.Periods;

namespace Domain.Abstractions;

public interface IPeriodRepository : IRepository<Period, PeriodId>
{
    Task<Period?> GetById(PeriodId id);
}
