using Domain.Entities.ModuleSubjects;
using Domain.DomainErrors;
using Application.UseCase.ModuleSubjects.Responses;

namespace Application.UseCase.ModuleSubjects.Queries.GetById;

public class GetModuleSubjectByIdQueryHandler : IRequestHandler<GetModuleSubjectByIdQuery, ErrorOr<ModuleSubjectResponse>>
{
    private readonly IModuleSubjectRepository _moduleSubjectRepository;

    public GetModuleSubjectByIdQueryHandler(IModuleSubjectRepository moduleSubjectRepository)
    {
        _moduleSubjectRepository = moduleSubjectRepository;
    }

    public async Task<ErrorOr<ModuleSubjectResponse>> Handle(GetModuleSubjectByIdQuery request, CancellationToken cancellationToken)
    {
        var moduleSubject = await _moduleSubjectRepository.GetByIdAsync(new ModuleSubjectId(request.Id), cancellationToken);

        if (moduleSubject is null)
        {
            return Errors.ModuleSubject.NotFound;
        }

        return new ModuleSubjectResponse(
            moduleSubject.Id.Value,
            moduleSubject.SubjectId.Value,
            moduleSubject.Subject?.Name,
            moduleSubject.ModuleId.Value,
            moduleSubject.SubjectNumber,
            moduleSubject.IsDeleted
        );
    }
}