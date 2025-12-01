using Domain.Entities.Programs;
using Domain.DomainErrors;

namespace Application.UseCase.Programs.Queries.GetById;

public class GetProgramByIdQueryHandler : IRequestHandler<GetProgramByIdQuery, ErrorOr<ProgramResponse>>
{
    private readonly IProgramRepository _programRepository;

    public GetProgramByIdQueryHandler(IProgramRepository programRepository)
    {
        _programRepository = programRepository;
    }

    public async Task<ErrorOr<ProgramResponse>> Handle(GetProgramByIdQuery request, CancellationToken cancellationToken)
    {
        var program = await _programRepository.GetById(new ProgramId(request.Id));

        if (program is null)
        {
            return Errors.Program.NotFound;
        }

        return new ProgramResponse(
            program.Id.Value,
            program.ProgramTypeId.Value,
            program.Name,
            program.TotalPeriods,
            program.IsDeleted // Added
        );
    }
}
