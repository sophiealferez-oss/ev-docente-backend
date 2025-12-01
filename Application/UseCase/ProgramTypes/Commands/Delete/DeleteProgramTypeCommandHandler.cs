using Domain.Entities.ProgramTypes;
using Domain.DomainErrors;

namespace Application.UseCase.ProgramTypes.Commands.Delete;

public class DeleteProgramTypeCommandHandler : IRequestHandler<DeleteProgramTypeCommand, ErrorOr<Unit>>
{
    private readonly IProgramTypeRepository _programTypeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProgramTypeCommandHandler(IProgramTypeRepository programTypeRepository, IUnitOfWork unitOfWork)
    {
        _programTypeRepository = programTypeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteProgramTypeCommand request, CancellationToken cancellationToken)
    {
        var programType = await _programTypeRepository.GetById(new ProgramTypeId(request.Id));

        if (programType is null)
        {
            return Errors.ProgramType.NotFound;
        }

        programType.SoftDelete();

        _programTypeRepository.Update(programType);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
