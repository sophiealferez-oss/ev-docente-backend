
using Domain.Entities.Students;

namespace Domain.Abstractions;

public interface IStudentRepository : IRepository<Student, StudentId>
{
    Task<Student?> GetById(StudentId id);
    Task<Student?> GetByDocumentAsync(string document);
    Task<Student?> GetByPhoneNumber(string phoneNumber);
    Task<IReadOnlyList<Student>> GetStudentsByShiftId(Domain.Entities.Shifts.ShiftId shiftId, CancellationToken cancellationToken = default);
}
