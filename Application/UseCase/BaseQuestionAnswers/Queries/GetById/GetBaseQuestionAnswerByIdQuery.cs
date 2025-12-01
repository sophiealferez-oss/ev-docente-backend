namespace Application.UseCase.BaseQuestionAnswers.Queries.GetById;

public record GetBaseQuestionAnswerByIdQuery(Guid Id) : IRequest<ErrorOr<BaseQuestionAnswerResponse>>;

public record BaseQuestionAnswerResponse(
    Guid Id,
    Guid EvaluationSessionId,
    Guid BaseQuestionId,
    decimal? Score,
    string? StudentAnswer,
    bool IsDeleted
);
