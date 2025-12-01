
using Domain.Entities.Shifts;

namespace Domain.Abstractions;

public interface IShiftRepository : IRepository<Shift, ShiftId>
{
    Task<Shift?> GetById(ShiftId id);
    Task<Shift?> GetByName(string name);
}
