using Domain.Entities.ProgramTypes;
using Domain.DomainErrors;

namespace Application.UseCase.ProgramTypes.Queries.GetById;

public class GetProgramTypeByIdQueryHandler : IRequestHandler<GetProgramTypeByIdQuery, ErrorOr<ProgramTypeResponse>>
{
    private readonly IProgramTypeRepository _programTypeRepository;

    public GetProgramTypeByIdQueryHandler(IProgramTypeRepository programTypeRepository)
    {
        _programTypeRepository = programTypeRepository;
    }

    public async Task<ErrorOr<ProgramTypeResponse>> Handle(GetProgramTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var programType = await _programTypeRepository.GetById(new ProgramTypeId(request.Id));

        if (programType is null)
        {
            return Errors.ProgramType.NotFound;
        }

        return new ProgramTypeResponse(
            programType.Id.Value,
            programType.Code,
            programType.IsDeleted // Added
        );
    }
}
