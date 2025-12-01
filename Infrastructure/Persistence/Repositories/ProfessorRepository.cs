using Domain.Abstractions;
using Domain.Entities.Professors;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ProfessorRepository : Repository<Professor, ProfessorId>, IProfessorRepository
{
    public ProfessorRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<Professor?> GetById(ProfessorId id)
    {
        var spec = new BaseSpecification<Professor>(p => p.Id == id);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<bool> AlreadyExists(string document)
    {
        return await DbContext.Set<Professor>()
            .AnyAsync(p => !p.IsDeleted && p.Document == document);
    }
}

