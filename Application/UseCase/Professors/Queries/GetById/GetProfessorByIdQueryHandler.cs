using Domain.Entities.Professors;
using Domain.DomainErrors;

namespace Application.UseCase.Professors.Queries.GetById;

public class GetProfessorByIdQueryHandler : IRequestHandler<GetProfessorByIdQuery, ErrorOr<ProfessorResponse>>
{
    private readonly IProfessorRepository _professorRepository;

    public GetProfessorByIdQueryHandler(IProfessorRepository professorRepository)
    {
        _professorRepository = professorRepository;
    }

    public async Task<ErrorOr<ProfessorResponse>> Handle(GetProfessorByIdQuery request, CancellationToken cancellationToken)
    {
        var professor = await _professorRepository.GetById(new ProfessorId(request.Id));

        if (professor is null)
        {
            return Errors.Professor.NotFound;
        }

        return new ProfessorResponse(
            professor.Id.Value,
            null, // Ya no se almacena ShiftId directamente en Professor
            professor.FullName,
            professor.Document,
            professor.Email,
            professor.IsDeleted
        );
    }
}
