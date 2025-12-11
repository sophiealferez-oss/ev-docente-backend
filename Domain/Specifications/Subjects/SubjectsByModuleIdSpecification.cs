using Domain.Entities.Modules;
using Domain.Entities.Subjects;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Domain.Specifications.Subjects;

public class SubjectsByModuleIdSpecification : BaseSpecification<Subject>
{
    public SubjectsByModuleIdSpecification(ModuleId moduleId)
        : base(s => s.ModuleId == moduleId && !s.IsDeleted)
    {
    }
}
