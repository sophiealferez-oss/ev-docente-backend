
using Domain.Entities.Programs;

namespace Domain.Abstractions;

public interface IProgramRepository : IRepository<Program, ProgramId>
{
    Task<Program?> GetById(ProgramId id);
    Task<Program?> GetByName(string name);
}
