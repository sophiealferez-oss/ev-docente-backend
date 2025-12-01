using Application.Abstractions.Messaging;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Students;

namespace Application.UseCase.EvaluationSessions.GetNextStep;

public record GetNextEvaluationStepQuery(
    EvaluationSessionId EvaluationSessionId,
    StudentId StudentId) : IQuery<EvaluationStepResponse>;
