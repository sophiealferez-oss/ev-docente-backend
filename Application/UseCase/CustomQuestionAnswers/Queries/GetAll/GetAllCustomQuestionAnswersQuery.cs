using Domain.Common.Querying;

namespace Application.UseCase.CustomQuestionAnswers.Queries.GetAll;

public record GetAllCustomQuestionAnswersQuery(PaginationParameters Pagination) : IRequest<PaginatedList<CustomQuestionAnswerResponse>>;

public record CustomQuestionAnswerResponse(
    Guid Id,
    Guid EvaluationSessionId,
    Guid CustomQuestionId,
    string? StudentAnswer,
    bool IsDeleted
);
