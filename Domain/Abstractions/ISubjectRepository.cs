
using Domain.Entities.Modules;
using Domain.Entities.Subjects;

namespace Domain.Abstractions;

public interface ISubjectRepository : IRepository<Subject, SubjectId>
{
    Task<int> CountByModuleIdAsync(ModuleId moduleId);
    Task<Subject?> GetById(SubjectId id);
    Task<Subject?> GetByName(string name);
    Task<Subject?> GetByModuleIdAndNumber(ModuleId moduleId, int subjectNumber);
}
