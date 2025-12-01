using Domain.Entities.Shifts;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;

namespace Infrastructure.Persistence.Repositories;

public class ShiftRepository : Repository<Shift, ShiftId>, IShiftRepository
{
    public ShiftRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<Shift?> GetById(ShiftId id)
    {
        var spec = new BaseSpecification<Shift>(s => s.Id == id);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<Shift?> GetByName(string name)
    {
        var spec = new BaseSpecification<Shift>(s => s.Name == name);
        return await FirstOrDefaultAsync(spec);
    }
}

