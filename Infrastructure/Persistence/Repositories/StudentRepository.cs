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
        // Normalizar el número de teléfono para buscar
        var normalized = NormalizePhoneNumber(phoneNumber);
        
        // Buscar por número exacto o por las últimas 10 cifras (número sin código de país)
        var last10Digits = normalized.Length >= 10 
            ? normalized.Substring(normalized.Length - 10) 
            : normalized;

        var student = await DbContext.Students
            .FirstOrDefaultAsync(s => 
                s.PhoneNumber == phoneNumber ||
                s.PhoneNumber == normalized ||
                s.PhoneNumber == last10Digits ||
                (s.PhoneNumber != null && s.PhoneNumber.EndsWith(last10Digits)));

        return student;
    }

    private static string NormalizePhoneNumber(string phoneNumber)
    {
        // Eliminar espacios, guiones y el signo +
        return phoneNumber
            .Replace(" ", "")
            .Replace("-", "")
            .Replace("+", "");
    }

    public async Task<Student?> GetByDocumentAsync(string document)
    {
        var spec = new BaseSpecification<Student>(s => s.Document == document);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<IReadOnlyList<Student>> GetStudentsByShiftId(Domain.Entities.Shifts.ShiftId shiftId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Students
            .Where(s => s.StudentShifts.Any(ss => ss.ShiftId == shiftId))
            .ToListAsync(cancellationToken);
    }
}

