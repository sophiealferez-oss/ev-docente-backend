using MediatR;
using ErrorOr;
using Domain.Entities.CutSummaries;

namespace Application.UseCase.CutSummaries.Commands;

public record GenerateCutSummaryCommand(
    Guid CutId,
    int CutNumber,
    string Period,
    string Subject,
    string Program,
    string Professor,
    Domain.Entities.Professors.ProfessorId ProfessorId,
    Domain.Entities.ModuleSubjects.ModuleSubjectId ModuleSubjectId,
    Domain.Entities.Modules.ModuleId ModuleId,
    Domain.Entities.Programs.ProgramId ProgramId,
    Domain.Entities.Periods.PeriodId PeriodId,
    decimal AverageScore,
    int TotalEvaluations,
    Dictionary<string, decimal> AverageScoresByCategory,
    List<string> CommonFeedback
) : IRequest<ErrorOr<CutSummary>>;