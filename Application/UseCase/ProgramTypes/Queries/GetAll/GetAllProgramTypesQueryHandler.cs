using Application.UseCase.ProgramTypes.Queries.GetAll;
using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.ProgramTypes;
using Domain.Specifications;
using MediatR;

namespace Application.UseCase.ProgramTypes.Queries.GetAll;

public class GetAllProgramTypesQueryHandler : IRequestHandler<GetAllProgramTypesQuery, PaginatedList<ProgramTypeResponse>>
{
    private readonly IProgramTypeRepository _programTypeRepository;

    public GetAllProgramTypesQueryHandler(IProgramTypeRepository programTypeRepository)
    {
        _programTypeRepository = programTypeRepository;
    }

    public async Task<PaginatedList<ProgramTypeResponse>> Handle(GetAllProgramTypesQuery request, CancellationToken cancellationToken)
    {
        var spec = new BaseSpecification<ProgramType>(ct => true);

        var totalCount = await _programTypeRepository.CountAsync(spec);

        spec.ApplyPaging((request.Pagination.Page - 1) * request.Pagination.PageSize, request.Pagination.PageSize);

        var programTypes = await _programTypeRepository.FindAsync(spec);

        var programTypeResponses = programTypes.Select(ct => new ProgramTypeResponse(
            ct.Id.Value,
            ct.Code,
            ct.IsDeleted // Added
        )).ToList();

        return new PaginatedList<ProgramTypeResponse>(
            programTypeResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
