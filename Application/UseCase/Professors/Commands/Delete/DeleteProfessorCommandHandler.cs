using Domain.Entities.Professors;
using Domain.DomainErrors;

namespace Application.UseCase.Professors.Commands.Delete;

public class DeleteProfessorCommandHandler : IRequestHandler<DeleteProfessorCommand, ErrorOr<Unit>>
{
    private readonly IProfessorRepository _professorRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProfessorCommandHandler(IProfessorRepository professorRepository, IUnitOfWork unitOfWork)
    {
        _professorRepository = professorRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteProfessorCommand request, CancellationToken cancellationToken)
    {
        var professor = await _professorRepository.GetById(new ProfessorId(request.Id));

        if (professor is null)
        {
            return Errors.Professor.NotFound;
        }

        professor.SoftDelete();

        _professorRepository.Update(professor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
