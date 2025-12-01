
using Domain.Common.Querying;

namespace Application.UseCase.CustomQuestions.Queries.GetAll;

public record GetAllCustomQuestionsQuery(PaginationParameters Pagination) : IRequest<PaginatedList<CustomQuestionResponse>>;

public record CustomQuestionResponse(
    Guid Id,
    Guid BaseQuestionAnswerId,
    Guid? ProfessorId,
    string StatementCustom,
    bool IsDeleted
);
