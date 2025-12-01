
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.EvaluationSessions;
using Domain.Primitives;

namespace Domain.DomainEvents.BaseQuestionAnswer;

public sealed record BaseQuestionAnswerCreatedDomainEvent(
    BaseQuestionAnswerId BaseQuestionAnswerId,
    EvaluationSessionId EvaluationSessionId,
    int? Score,
    string? StudentAnswer
    ) : DomainEvent;
