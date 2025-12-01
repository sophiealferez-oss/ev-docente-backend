using Domain.Entities.Programs;
using Domain.Entities.ProgramTypes;
using Domain.DomainErrors;

namespace Application.UseCase.Programs.Commands.Update;

public class UpdateProgramCommandHandler : IRequestHandler<UpdateProgramCommand, ErrorOr<Unit>>
{
    private readonly IProgramRepository _programRepository;
    private readonly IProgramTypeRepository _programTypeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProgramCommandHandler(IProgramRepository programRepository, IProgramTypeRepository programTypeRepository, IUnitOfWork unitOfWork)
    {
        _programRepository = programRepository;
        _programTypeRepository = programTypeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateProgramCommand request, CancellationToken cancellationToken)
    {
        var program = await _programRepository.GetById(new ProgramId(request.Id));
        if (program is null)
        {
            return Errors.Program.NotFound;
        }

        var programType = await _programTypeRepository.GetById(new ProgramTypeId(request.ProgramTypeId));
        if (programType is null)
        {
            return Errors.ProgramType.NotFound;
        }

        var existingProgram = await _programRepository.GetByName(request.Name);
        if (existingProgram is not null && existingProgram.Id != program.Id)
        {
            return Errors.Program.AlreadyExists;
        }

        program.Update(new ProgramTypeId(request.ProgramTypeId), request.Name, request.TotalPeriods);

        _programRepository.Update(program);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
