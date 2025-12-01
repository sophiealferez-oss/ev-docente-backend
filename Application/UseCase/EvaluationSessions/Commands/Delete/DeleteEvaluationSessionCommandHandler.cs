using Domain.DomainErrors;
using Domain.Entities.EvaluationSessions;

namespace Application.UseCase.EvaluationSessions.Commands.Delete;

public class DeleteEvaluationSessionCommandHandler : IRequestHandler<DeleteEvaluationSessionCommand, ErrorOr<Unit>>
{
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteEvaluationSessionCommandHandler(IEvaluationSessionRepository evaluationSessionRepository, IUnitOfWork unitOfWork)
    {
        _evaluationSessionRepository = evaluationSessionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteEvaluationSessionCommand request, CancellationToken cancellationToken)
    {
        var evaluationSession = await _evaluationSessionRepository.GetByIdAsync(new EvaluationSessionId(request.Id), cancellationToken);

        if (evaluationSession is null)
        {
            return Errors.EvaluationSession.NotFound;
        }

        evaluationSession.SoftDelete();

        _evaluationSessionRepository.Update(evaluationSession);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
