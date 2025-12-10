using Domain.DomainErrors;
using Domain.Entities.EvaluationSessions;


namespace Application.UseCase.EvaluationSessions.Queries.GetById;

public class GetEvaluationSessionByIdQueryHandler : IRequestHandler<GetEvaluationSessionByIdQuery, ErrorOr<EvaluationSessionResponse>>
{
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;

    public GetEvaluationSessionByIdQueryHandler(IEvaluationSessionRepository evaluationSessionRepository)
    {
        _evaluationSessionRepository = evaluationSessionRepository;
    }

    public async Task<ErrorOr<EvaluationSessionResponse>> Handle(GetEvaluationSessionByIdQuery request, CancellationToken cancellationToken)
    {
        var session = await _evaluationSessionRepository.GetByIdAsync(new EvaluationSessionId(request.Id), cancellationToken);

        if (session is null)
        {
            return Errors.EvaluationSession.NotFound;
        }

        return new EvaluationSessionResponse(
            session.Id.Value,
            session.StudentId.Value,
            session.ProgramId.Value,
            session.PeriodId.Value,
            session.ModuleId.Value,
            session.ModuleSubjectId.Value,
            session.CutId.Value,
            session.ProfessorId.Value,
            session.RegisteredAt,
            session.ScheduledDateTime,
            session.Status,
            session.IsDeleted,
            session.Summary?.Value
        );
    }
}
