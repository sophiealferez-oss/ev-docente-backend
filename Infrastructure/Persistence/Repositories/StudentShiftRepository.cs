using Domain.Entities;
using Domain.Entities.Students;
using Domain.Entities.Shifts;
using Domain.ValueObjects;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;

namespace Infrastructure.Persistence.Repositories;

public class StudentShiftRepository : Repository<StudentShift, StudentShiftId>, IStudentShiftRepository
{
    public StudentShiftRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<StudentShift?> GetById(StudentShiftId id)
    {
        var spec = new BaseSpecification<StudentShift>(ss => ss.Id == id);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<StudentShift?> GetByStudentIdAndShiftId(StudentId studentId, ShiftId shiftId)
    {
        var spec = new BaseSpecification<StudentShift>(ss => ss.StudentId == studentId && ss.ShiftId == shiftId);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<IEnumerable<StudentShift>> GetByStudentId(StudentId studentId)
    {
        var spec = new BaseSpecification<StudentShift>(ss => ss.StudentId == studentId);
        return await FindAsync(spec);
    }

    public async Task<IEnumerable<StudentShift>> GetByShiftId(ShiftId shiftId)
    {
        var spec = new BaseSpecification<StudentShift>(ss => ss.ShiftId == shiftId);
        return await FindAsync(spec);
    }
}

