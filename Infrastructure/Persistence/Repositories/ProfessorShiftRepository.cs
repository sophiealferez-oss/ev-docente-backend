using Domain.Entities.Professors;
using Domain.Entities;
using Domain.Entities.Shifts;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Domain.Abstractions;
using Domain.Specifications;
using Infrastructure.Persistence.Repositories.Common;

namespace Infrastructure.Persistence.Repositories;

public class ProfessorShiftRepository : Repository<ProfessorShift, ProfessorShiftId>, IProfessorShiftRepository
{
    public ProfessorShiftRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<ProfessorShift?> GetByProfessorAndShiftAsync(ProfessorId professorId, ShiftId shiftId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Set<ProfessorShift>()
            .FirstOrDefaultAsync(ps => ps.ProfessorId == professorId && ps.ShiftId == shiftId, cancellationToken);
    }
}