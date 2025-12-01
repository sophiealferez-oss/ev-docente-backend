using Domain.Entities.Cuts;
using Domain.Entities.Professors;
using Domain.Entities.Subjects;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;

namespace Application.Common.Responses;

public record CutSummaryForSubjectResponse(
    Guid Id,
    Guid CutId,
    Guid ProfessorId,
    Guid SubjectId,
    Guid ModuleId,
    Guid ProgramId,
    Guid PeriodId,
    string Summary,
    int TotalTokens,
    DateTime CreatedAt);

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

public record CutResponse(
    Guid Id,
    int Number,
    DateTime StartDate,
    DateTime EndDate,
    bool IsClosed,
    bool IsDeleted);

public record ProfessorResponse(
    Guid Id,
    string Document,
    string? FullName,
    string? Email,
    string? PhoneNumber,
    bool IsDeleted);

public record SubjectResponse(
    Guid Id,
    int Number,
    string? Name,
    bool IsDeleted);

public record ModuleResponse(
    Guid Id,
    int Number,
    string? Name,
    bool IsDeleted);

public record ProgramResponse(
    Guid Id,
    string Name,
    string? Code,
    bool IsDeleted);

public record PeriodResponse(
    Guid Id,
    int Number,
    string? Name,
    bool IsDeleted);