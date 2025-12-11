using Domain.Entities.Modules;
using Domain.Entities.Subjects;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Domain.Specifications.Subjects;

public class SubjectByModuleIdAndNameSpecification : BaseSpecification<Subject>
{
    public SubjectByModuleIdAndNameSpecification(ModuleId moduleId, string name)
        : base(s => s.ModuleId == moduleId && s.Name == name && !s.IsDeleted)
    {
    }
}
