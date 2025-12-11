using Domain.Entities.Programs;
using Domain.Entities.ProgramTypes;
using Domain.Entities.Periods;
using Domain.Entities.Modules;
using Domain.DomainErrors;
using Domain.Abstractions;

namespace Application.UseCase.Programs.Commands.Create;

public class CreateProgramCommandHandler : IRequestHandler<CreateProgramCommand, ErrorOr<Guid>>
{
    private readonly IProgramRepository _programRepository;
    private readonly IProgramTypeRepository _programTypeRepository;
    private readonly IPeriodRepository _periodRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProgramCommandHandler(
        IProgramRepository programRepository, 
        IProgramTypeRepository programTypeRepository, 
        IPeriodRepository periodRepository,
        IModuleRepository moduleRepository,
        IUnitOfWork unitOfWork)
    {
        _programRepository = programRepository;
        _programTypeRepository = programTypeRepository;
        _periodRepository = periodRepository;
        _moduleRepository = moduleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateProgramCommand request, CancellationToken cancellationToken)
    {
        var programType = await _programTypeRepository.GetById(new ProgramTypeId(request.ProgramTypeId));
        if (programType is null)
        {
            return Errors.ProgramType.NotFound;
        }

        var existingProgram = await _programRepository.GetByName(request.Name);
        if (existingProgram is not null)
        {
            return Errors.Program.AlreadyExists;
        }

        var program = new Program(
            new ProgramId(Guid.NewGuid()),
            new ProgramTypeId(request.ProgramTypeId),
            request.Name,
            request.TotalPeriods
        );

        _programRepository.Add(program);

        // Crear automáticamente los períodos si se especificó un número total de períodos
        // Todas las entidades se agregan al contexto y se guardan en UNA sola transacción
        // para garantizar atomicidad (todo se guarda o nada se guarda)
        if (request.TotalPeriods > 0)
        {
            for (int periodNumber = 1; periodNumber <= request.TotalPeriods; periodNumber++)
            {
                var period = new Period(
                    new PeriodId(Guid.NewGuid()),
                    program.Id,
                    periodNumber
                );

                _periodRepository.Add(period);

                // Crear automáticamente 3 módulos para cada período
                for (int moduleNumber = 1; moduleNumber <= 3; moduleNumber++)
                {
                    var module = new Module(
                        new ModuleId(Guid.NewGuid()),
                        period.Id,
                        moduleNumber
                    );

                    _moduleRepository.Add(module);
                }
            }
        }

        // Un solo SaveChangesAsync para toda la operación - garantiza atomicidad
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return program.Id.Value;
    }
}
