using Domain.Common.Querying;

namespace Application.UseCase.EvaluationSessions.Queries.GetAll;

public record GetAllEvaluationSessionsQuery(
    PaginationParameters Pagination,
    string? Status = null) : IRequest<PaginatedList<EvaluationSessionResponse>>;

public record EvaluationSessionResponse(
    Guid Id,
    Guid StudentId,
    Guid ProgramId,
    Guid PeriodId,
    Guid ModuleId,
    Guid ModuleSubjectId,
    Guid CutId,
    Guid ProfessorId,
    DateTime RegisteredAt,
    DateTime? ScheduledDateTime,
    string Status,
    bool IsDeleted,
    string? Summary = null
);
