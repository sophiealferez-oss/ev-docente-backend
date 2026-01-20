using Domain.Entities;
using Domain.Entities.Students;
using Domain.Entities.Shifts;
using Domain.ValueObjects;

namespace Domain.Abstractions;

public interface IStudentShiftRepository : IRepository<StudentShift, StudentShiftId>
{
    Task<StudentShift?> GetById(StudentShiftId id);
    Task<StudentShift?> GetByStudentIdAndShiftId(StudentId studentId, ShiftId shiftId);
    Task<IEnumerable<StudentShift>> GetByStudentId(StudentId studentId);
    Task<IEnumerable<StudentShift>> GetByShiftId(ShiftId shiftId);
}

