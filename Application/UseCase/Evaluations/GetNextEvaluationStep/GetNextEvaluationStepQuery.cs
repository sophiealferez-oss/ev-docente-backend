using Application.Abstractions.Messaging;
using Application.UseCase.Evaluations.GetNextEvaluationStep;

namespace Application.UseCase.Evaluations.GetNextEvaluationStep;

public record GetNextEvaluationStepQuery(
    Guid StudentId,
    Guid EvaluationSessionId
) : IQuery<EvaluationStepResponse>;