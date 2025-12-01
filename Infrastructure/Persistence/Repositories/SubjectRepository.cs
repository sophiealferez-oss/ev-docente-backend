using Domain.Entities.Subjects;
using Domain.Entities.Modules;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;

namespace Infrastructure.Persistence.Repositories;

public class SubjectRepository : Repository<Subject, SubjectId>, ISubjectRepository
{
    public SubjectRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<Subject?> GetById(SubjectId id)
    {
        var spec = new BaseSpecification<Subject>(s => s.Id == id);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<int> CountByModuleIdAsync(ModuleId moduleId)
    {
        var spec = new BaseSpecification<Subject>(s => s.ModuleId == moduleId);
        return await CountAsync(spec);
    }

    public async Task<Subject?> GetByModuleIdAndNumber(ModuleId moduleId, int subjectNumber)
    {
        var spec = new BaseSpecification<Subject>(s => s.ModuleId == moduleId && s.SubjectNumber == subjectNumber);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<Subject?> GetByName(string name)
    {
        var spec = new BaseSpecification<Subject>(s => s.Name == name);
        return await FirstOrDefaultAsync(spec);
    }
}
