using Domain.DomainErrors;
using Domain.Entities.Cuts;

namespace Application.UseCase.Cuts.Queries.GetById;

public class GetCutByIdQueryHandler : IRequestHandler<GetCutByIdQuery, ErrorOr<CutResponse>>
{
    private readonly ICutRepository _cutRepository;

    public GetCutByIdQueryHandler(ICutRepository cutRepository)
    {
        _cutRepository = cutRepository;
    }

    public async Task<ErrorOr<CutResponse>> Handle(GetCutByIdQuery request, CancellationToken cancellationToken)
    {
        var cut = await _cutRepository.GetById(new CutId(request.Id));

        if (cut is null)
        {
            return Errors.Cut.NotFound;
        }

        return new CutResponse(
            cut.Id.Value,
            cut.ModuleSubjectId.Value,
            cut.CutNumber,
            cut.IsDeleted // Added
        );
    }
}
