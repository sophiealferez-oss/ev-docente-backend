
using Domain.Entities.Cuts;
using Domain.Entities.Subjects;
using Domain.Entities.ModuleSubjects;

namespace Domain.Abstractions;

public interface ICutRepository : IRepository<Cut, CutId>
{
    Task<Cut?> GetById(CutId id);
    Task<int> CountByModuleSubjectIdAsync(ModuleSubjectId moduleSubjectId);
    Task<Cut?> GetByModuleSubjectIdAndNumberAsync(ModuleSubjectId moduleSubjectId, int cutNumber);
    Task<Cut?> GetActiveCutAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Cut>> GetByModuleSubjectIdAsync(ModuleSubjectId moduleSubjectId, CancellationToken cancellationToken = default);
}
