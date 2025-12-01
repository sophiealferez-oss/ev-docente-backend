using Domain.Entities.Students;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;

namespace Infrastructure.Persistence.Repositories;

public class StudentRepository : Repository<Student, StudentId>, IStudentRepository
{
    public StudentRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<Student?> GetById(StudentId id)
    {
        var spec = new BaseSpecification<Student>(s => s.Id == id);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<Student?> GetByPhoneNumber(string phoneNumber)
    {
        var spec = new BaseSpecification<Student>(s => s.PhoneNumber == phoneNumber);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<Student?> GetByDocumentAsync(string document)
    {
        var spec = new BaseSpecification<Student>(s => s.Document == document);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<IReadOnlyList<Student>> GetStudentsByShiftId(Domain.Entities.Shifts.ShiftId shiftId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Students
            .Where(s => s.ShiftId == shiftId)
            .ToListAsync(cancellationToken);
    }
}

