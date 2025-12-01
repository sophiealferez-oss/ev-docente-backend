using Domain.Entities.ProgramTypes;
using Domain.DomainErrors;

namespace Application.UseCase.ProgramTypes.Commands.Create;

public class CreateProgramTypeCommandHandler : IRequestHandler<CreateProgramTypeCommand, ErrorOr<Guid>>
{
    private readonly IProgramTypeRepository _programTypeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProgramTypeCommandHandler(IProgramTypeRepository programTypeRepository, IUnitOfWork unitOfWork)
    {
        _programTypeRepository = programTypeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateProgramTypeCommand request, CancellationToken cancellationToken)
    {
        var existingProgramType = await _programTypeRepository.GetByCode(request.Code);
        if (existingProgramType is not null)
        {
            return Errors.ProgramType.AlreadyExists;
        }

        var programType = new ProgramType(
            new ProgramTypeId(Guid.NewGuid()),
            request.Code
        );

        _programTypeRepository.Add(programType);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return programType.Id.Value;
    }
}
