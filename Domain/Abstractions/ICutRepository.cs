
using Domain.Entities.Cuts;
using Domain.Entities.Subjects;

namespace Domain.Abstractions;

public interface ICutRepository : IRepository<Cut, CutId>
{
    Task<Cut?> GetById(CutId id);
    Task<int> CountBySubjectIdAsync(SubjectId subjectId);
    Task<Cut?> GetBySubjectIdAndNumberAsync(SubjectId subjectId, int cutNumber);
    Task<Cut?> GetActiveCutAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Cut>> GetBySubjectIdAsync(SubjectId subjectId, CancellationToken cancellationToken = default);
}
