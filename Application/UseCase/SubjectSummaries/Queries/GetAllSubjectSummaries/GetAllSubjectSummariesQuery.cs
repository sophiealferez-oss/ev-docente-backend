using Domain.Common.Querying;
using Domain.Entities.ModuleSubjects;
using Application.Common.Responses;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.Modules;
using Domain.Entities.Professors;
using Domain.Entities.Subjects;


namespace Application.UseCase.SubjectSummaries.Queries.GetAllSubjectSummaries;

public record GetAllSubjectSummariesQuery(
    PaginationParameters Pagination,
    SubjectSummaryFilterParameters? Filters = null) : IRequest<PaginatedList<SubjectSummaryResponse>>;

public record SubjectSummaryFilterParameters(
    Guid? ModuleSubjectId = null,
    Guid? ProfessorId = null,
    Guid? ModuleId = null,
    Guid? ProgramId = null,
    Guid? PeriodId = null,
    string? Search = null
);

public record SubjectSummaryResponse(
    Guid Id,
    Guid ModuleSubjectId,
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
    SubjectResponse? Subject = null,
    ProfessorResponse? Professor = null,
    ModuleResponse? Module = null,
    ProgramResponse? Program = null,
    PeriodResponse? Period = null,
    CutSummaryForSubjectResponse? CutSummary1 = null,
    CutSummaryForSubjectResponse? CutSummary2 = null,
    CutSummaryForSubjectResponse? CutSummary3 = null
);

public record CutSummaryForSubjectResponse(
    Guid Id,
    Guid CutId,
    Guid ProfessorId,
    Guid ModuleSubjectId, // Changed from SubjectId
    Guid ModuleId,
    Guid ProgramId,
    Guid PeriodId,
    string SummaryValue,
    int TotalTokens,
    DateTime CreatedAt
);