using MediatR;
using ErrorOr;
using Domain.Entities.SubjectSummaries;

namespace Application.UseCase.SubjectSummaries.Commands;

public record GenerateSubjectSummaryCommand(
    string Period,
    string Subject,
    string Program,
    string Professor,
    decimal FinalAverageScore,
    int TotalEvaluations,
    Dictionary<int, decimal> CutAverageScores,
    Dictionary<string, Dictionary<int, decimal>> CategoryScoresByCut,
    List<string> EvolutionNotes
) : IRequest<ErrorOr<SubjectSummary>>;