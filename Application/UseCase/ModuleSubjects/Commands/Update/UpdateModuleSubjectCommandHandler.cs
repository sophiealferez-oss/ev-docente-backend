using Domain.Entities.ModuleSubjects;
using Domain.DomainErrors;

namespace Application.UseCase.ModuleSubjects.Commands.Update;

public class UpdateModuleSubjectCommandHandler : IRequestHandler<UpdateModuleSubjectCommand, ErrorOr<Unit>>
{
    private readonly IModuleSubjectRepository _moduleSubjectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateModuleSubjectCommandHandler(IModuleSubjectRepository moduleSubjectRepository, IUnitOfWork unitOfWork)
    {
        _moduleSubjectRepository = moduleSubjectRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateModuleSubjectCommand request, CancellationToken cancellationToken)
    {
        var moduleSubject = await _moduleSubjectRepository.GetByIdAsync(new ModuleSubjectId(request.Id), cancellationToken);

        if (moduleSubject is null)
        {
            return Errors.ModuleSubject.NotFound;
        }

        moduleSubject.Update(request.SubjectNumber);

        _moduleSubjectRepository.Update(moduleSubject);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}