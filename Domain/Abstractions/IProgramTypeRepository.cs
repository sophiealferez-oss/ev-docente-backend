
using Domain.Entities.ProgramTypes;

namespace Domain.Abstractions;

public interface IProgramTypeRepository : IRepository<ProgramType, ProgramTypeId>
{
    Task<ProgramType?> GetById(ProgramTypeId id);
    Task<ProgramType?> GetByCode(string code);
}
