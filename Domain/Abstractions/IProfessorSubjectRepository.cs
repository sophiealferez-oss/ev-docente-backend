
using System.Threading;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.Professors;
using Domain.Entities.Subjects;

namespace Domain.Abstractions;

public interface IProfessorSubjectRepository : IRepository<ProfessorSubject, ProfessorSubjectId>
{
    Task<ProfessorSubject?> GetById(ProfessorSubjectId id);
    Task<ProfessorSubject?> GetByProfessorIdAndSubjectId(ProfessorId professorId, SubjectId subjectId);
    Task<ProfessorSubject?> GetActiveBySubjectId(SubjectId subjectId, CancellationToken cancellationToken = default);
}
