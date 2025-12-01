using Domain.Entities.Programs;
using Domain.DomainErrors;

namespace Application.UseCase.Programs.Commands.Delete;

public class DeleteProgramCommandHandler : IRequestHandler<DeleteProgramCommand, ErrorOr<Unit>>
{
    private readonly IProgramRepository _programRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProgramCommandHandler(IProgramRepository programRepository, IUnitOfWork unitOfWork)
    {
        _programRepository = programRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteProgramCommand request, CancellationToken cancellationToken)
    {
        var program = await _programRepository.GetById(new ProgramId(request.Id));

        if (program is null)
        {
            return Errors.Program.NotFound;
        }

        program.SoftDelete();

        _programRepository.Update(program);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
