using Domain.Entities.EvaluationSessions;
using MediatR;
using ErrorOr;

namespace Application.UseCase.EvaluationSessions.Queries.GetNextEvaluationStep;

public record GetNextEvaluationStepQuery(
    EvaluationSessionId EvaluationSessionId
) : IRequest<ErrorOr<EvaluationStepResponse>>;