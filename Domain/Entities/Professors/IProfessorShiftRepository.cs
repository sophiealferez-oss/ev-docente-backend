using Domain.Abstractions;
using Domain.Entities;
using Domain.Entities.Professors;
using Domain.Entities.Shifts;
using Domain.ValueObjects;

namespace Domain.Entities.Professors;

public interface IProfessorShiftRepository : IRepository<ProfessorShift, ProfessorShiftId>
{
    Task<ProfessorShift?> GetByProfessorAndShiftAsync(ProfessorId professorId, ShiftId shiftId, CancellationToken cancellationToken = default);
}