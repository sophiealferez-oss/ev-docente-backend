using Domain.Entities.Programs;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;

namespace Infrastructure.Persistence.Repositories;

public class ProgramRepository : Repository<Program, ProgramId>, IProgramRepository
{
    public ProgramRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<Program?> GetById(ProgramId id)
    {
        var spec = new BaseSpecification<Program>(c => c.Id == id);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<Program?> GetByName(string name)
    {
        var spec = new BaseSpecification<Program>(c => c.Name == name);
        return await FirstOrDefaultAsync(spec);
    }
}
