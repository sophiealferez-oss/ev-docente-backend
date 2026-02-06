using Domain.DomainErrors;
using Domain.Entities.EvaluationSessions;

namespace Application.UseCase.EvaluationSessions.Commands.Update;

public class UpdateEvaluationSessionCommandHandler : IRequestHandler<UpdateEvaluationSessionCommand, ErrorOr<Unit>>
{
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEvaluationSessionCommandHandler(IEvaluationSessionRepository evaluationSessionRepository, IUnitOfWork unitOfWork)
    {
        _evaluationSessionRepository = evaluationSessionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateEvaluationSessionCommand request, CancellationToken cancellationToken)
    {
        var evaluationSession = await _evaluationSessionRepository.GetByIdAsync(new EvaluationSessionId(request.Id), cancellationToken);

        if (evaluationSession is null)
        {
            return Errors.EvaluationSession.NotFound;
        }

        evaluationSession.UpdateStatus(request.Status);

        if (request.ScheduledDateTime.HasValue)
        {
            evaluationSession.ScheduleEvaluation(request.ScheduledDateTime.Value, request.ScheduleExpiresAt);
        }

        _evaluationSessionRepository.Update(evaluationSession);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
