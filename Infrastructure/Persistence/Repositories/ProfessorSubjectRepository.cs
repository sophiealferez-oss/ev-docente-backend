using System.Threading;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.Professors;
using Domain.Entities.Subjects;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ProfessorSubjectRepository : Repository<ProfessorSubject, ProfessorSubjectId>, IProfessorSubjectRepository
{
    public ProfessorSubjectRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<ProfessorSubject?> GetById(ProfessorSubjectId id)
    {
        var spec = new BaseSpecification<ProfessorSubject>(ps => ps.Id == id);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<ProfessorSubject?> GetByProfessorIdAndSubjectId(ProfessorId professorId, SubjectId subjectId)
    {
        var spec = new BaseSpecification<ProfessorSubject>(ps => ps.ProfessorId == professorId && ps.SubjectId == subjectId);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<ProfessorSubject?> GetActiveBySubjectId(SubjectId subjectId, CancellationToken cancellationToken = default)
    {
        return await DbContext.ProfessorSubjects
            .Include(ps => ps.Professor)
            .Where(ps => !ps.IsDeleted && ps.SubjectId == subjectId)
            .OrderBy(ps => ps.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
