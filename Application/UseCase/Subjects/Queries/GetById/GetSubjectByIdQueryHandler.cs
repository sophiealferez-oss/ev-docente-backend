using Domain.Entities.Subjects;
using Domain.DomainErrors;

namespace Application.UseCase.Subjects.Queries.GetById;

public class GetSubjectByIdQueryHandler : IRequestHandler<GetSubjectByIdQuery, ErrorOr<SubjectResponse>>
{
    private readonly ISubjectRepository _subjectRepository;

    public GetSubjectByIdQueryHandler(ISubjectRepository subjectRepository)
    {
        _subjectRepository = subjectRepository;
    }

    public async Task<ErrorOr<SubjectResponse>> Handle(GetSubjectByIdQuery request, CancellationToken cancellationToken)
    {
        var subject = await _subjectRepository.GetById(new SubjectId(request.Id));

        if (subject is null)
        {
            return Errors.Subject.NotFound;
        }

        return new SubjectResponse(
            subject.Id.Value,
            subject.ModuleId.Value,
            subject.SubjectNumber,
            subject.Name,
            subject.IsDeleted // Added
        );
    }
}
