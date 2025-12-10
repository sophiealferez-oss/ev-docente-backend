
using System.Threading;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.Professors;
using Domain.Entities.ModuleSubjects;

namespace Domain.Abstractions;

public interface IProfessorSubjectRepository : IRepository<ProfessorSubject, ProfessorSubjectId>
{
    Task<ProfessorSubject?> GetById(ProfessorSubjectId id);
    Task<ProfessorSubject?> GetByProfessorIdAndModuleSubjectId(ProfessorId professorId, ModuleSubjectId moduleSubjectId);
    Task<ProfessorSubject?> GetActiveByModuleSubjectId(ModuleSubjectId moduleSubjectId, CancellationToken cancellationToken = default);
    Task<int> CountActiveByProfessorIdAndModuleSubjectId(ProfessorId professorId, ModuleSubjectId moduleSubjectId, CancellationToken cancellationToken = default);
}
