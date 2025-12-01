using Application.Common.Responses;

namespace Application.UseCase.SubjectSummaries.Queries.GetAllSubjectSummaries;

public record SubjectSummaryResponse(
    Guid Id,
    Guid SubjectId,
    Guid ProfessorId,
    Guid ModuleId,
    Guid ProgramId,
    Guid PeriodId,
    Guid? CutSummary1Id,
    Guid? CutSummary2Id,
    Guid? CutSummary3Id,
    string FinalSummary,
    int TotalTokens,
    DateTime CreatedAt,
    SubjectResponse? Subject,
    ProfessorResponse? Professor,
    ModuleResponse? Module,
    ProgramResponse? Program,
    PeriodResponse? Period,
    CutSummaryForSubjectResponse? CutSummary1,
    CutSummaryForSubjectResponse? CutSummary2,
    CutSummaryForSubjectResponse? CutSummary3);