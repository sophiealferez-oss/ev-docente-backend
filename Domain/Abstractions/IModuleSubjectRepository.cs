using Domain.Entities.ModuleSubjects;
using Domain.Entities.Modules;
using Domain.Entities.Subjects;
using Domain.Primitives;

namespace Domain.Abstractions;

public interface IModuleSubjectRepository : IRepository<ModuleSubject, ModuleSubjectId>
{
    Task<ModuleSubject?> GetByModuleIdAndSubjectNumber(ModuleId moduleId, int subjectNumber, CancellationToken cancellationToken = default);
    Task<ModuleSubject?> GetByModuleIdAndSubjectNumberAndSubjectId(ModuleId moduleId, int subjectNumber, SubjectId subjectId, CancellationToken cancellationToken = default);
    Task<int> CountByModuleIdAsync(ModuleId moduleId, CancellationToken cancellationToken = default);
    Task<int> CountUniqueSubjectsByModuleIdAsync(ModuleId moduleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ModuleSubject>> GetByModuleIdAsync(ModuleId moduleId, CancellationToken cancellationToken = default);
}