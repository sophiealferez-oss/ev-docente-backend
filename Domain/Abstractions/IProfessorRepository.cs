
using Domain.Entities.Professors;

namespace Domain.Abstractions;

public interface IProfessorRepository : IRepository<Professor, ProfessorId>
{
    Task<Professor?> GetById(ProfessorId id);
    Task<bool> AlreadyExists(string document);
}
