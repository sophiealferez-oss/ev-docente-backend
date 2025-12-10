namespace Application.UseCase.EvaluationSessions.Queries.GetById;

public record GetEvaluationSessionByIdQuery(Guid Id) : IRequest<ErrorOr<EvaluationSessionResponse>>;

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
