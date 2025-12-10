using Domain.Entities.ProfessorSubjects;
using Domain.DomainErrors;

namespace Application.UseCase.ProfessorSubjects.Queries.GetById;

public class GetProfessorSubjectByIdQueryHandler : IRequestHandler<GetProfessorSubjectByIdQuery, ErrorOr<ProfessorSubjectResponse>>
{
    private readonly IProfessorSubjectRepository _professorSubjectRepository;

    public GetProfessorSubjectByIdQueryHandler(IProfessorSubjectRepository professorSubjectRepository)
    {
        _professorSubjectRepository = professorSubjectRepository;
    }

    public async Task<ErrorOr<ProfessorSubjectResponse>> Handle(GetProfessorSubjectByIdQuery request, CancellationToken cancellationToken)
    {
        var professorSubject = await _professorSubjectRepository.GetById(new ProfessorSubjectId(request.Id));

        if (professorSubject is null)
        {
            return Errors.ProfessorSubject.NotFound;
        }

        return new ProfessorSubjectResponse(
            professorSubject.Id.Value,
            professorSubject.ProfessorId.Value,
            professorSubject.ModuleSubjectId.Value,
            professorSubject.IsDeleted // Added
        );
    }
}
