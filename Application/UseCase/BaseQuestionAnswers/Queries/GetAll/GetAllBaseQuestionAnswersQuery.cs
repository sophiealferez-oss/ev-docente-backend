using Domain.Common.Querying;

namespace Application.UseCase.BaseQuestionAnswers.Queries.GetAll;

public record GetAllBaseQuestionAnswersQuery(PaginationParameters Pagination) : IRequest<PaginatedList<BaseQuestionAnswerResponse>>;

public record BaseQuestionAnswerResponse(
    Guid Id,
    Guid EvaluationSessionId,
    Guid BaseQuestionId,
    decimal? Score,
    string? StudentAnswer,
    bool IsDeleted
);
