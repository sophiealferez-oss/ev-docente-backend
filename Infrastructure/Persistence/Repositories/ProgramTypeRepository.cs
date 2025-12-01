using Domain.Entities.ProgramTypes;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;

namespace Infrastructure.Persistence.Repositories;

public class ProgramTypeRepository : Repository<ProgramType, ProgramTypeId>, IProgramTypeRepository
{
    public ProgramTypeRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<ProgramType?> GetById(ProgramTypeId id)
    {
        var spec = new BaseSpecification<ProgramType>(ct => ct.Id == id);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<ProgramType?> GetByCode(string code)
    {
        var spec = new BaseSpecification<ProgramType>(ct => ct.Code == code);
        return await FirstOrDefaultAsync(spec);
    }
}
