using Application.Common.Responses;

namespace Application.UseCase.CutSummaries.Queries.GetAllCutSummaries;

public record CutSummaryResponse(
    Guid Id,
    Guid CutId,
    Guid ProfessorId,
    Guid ModuleSubjectId,
    Guid ModuleId,
    Guid ProgramId,
    Guid PeriodId,
    string Summary,
    decimal AverageScore,
    int TotalEvaluations,
    int TotalTokens,
    DateTime CreatedAt,
    CutResponse? Cut,
    ProfessorResponse? Professor,
    SubjectResponse? Subject,
    ModuleResponse? Module,
    ProgramResponse? Program,
    PeriodResponse? Period);