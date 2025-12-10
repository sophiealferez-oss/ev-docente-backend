using Domain.Entities.ModuleSubjects;
using Domain.DomainErrors;

namespace Application.UseCase.ModuleSubjects.Commands.Delete;

public class DeleteModuleSubjectCommandHandler : IRequestHandler<DeleteModuleSubjectCommand, ErrorOr<Unit>>
{
    private readonly IModuleSubjectRepository _moduleSubjectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteModuleSubjectCommandHandler(IModuleSubjectRepository moduleSubjectRepository, IUnitOfWork unitOfWork)
    {
        _moduleSubjectRepository = moduleSubjectRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteModuleSubjectCommand request, CancellationToken cancellationToken)
    {
        var moduleSubject = await _moduleSubjectRepository.GetByIdAsync(new ModuleSubjectId(request.Id), cancellationToken);

        if (moduleSubject is null)
        {
            return Errors.ModuleSubject.NotFound;
        }

        moduleSubject.SoftDelete();

        _moduleSubjectRepository.Update(moduleSubject);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}