using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.Modules;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.Cuts;
using Domain.Entities.Professors;
using Domain.Entities.EvaluationSessions;
using Domain.Primitives;
using Domain.ValueObjects;
using ErrorOr;
using System.Text.Json; // Added for JSON serialization

namespace Domain.Entities.CutSummaries;

public sealed class CutSummary : AggregateRoot<CutSummaryId>
{
    public CutId CutId { get; private set; }
    public ProfessorId ProfessorId { get; private set; }
    public ModuleSubjectId ModuleSubjectId { get; private set; }
    public ModuleId ModuleId { get; private set; }
    public ProgramId ProgramId { get; private set; }
    public PeriodId PeriodId { get; private set; }
    public CutSummaryValue Summary { get; private set; } = null!;
    public int TotalTokens { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // New properties for aggregation
    public decimal AverageScore { get; private set; }
    public int TotalEvaluations { get; private set; }
    public string AverageScoresByCategoryJson { get; private set; } = string.Empty; // Store as JSON string

    // Navigation properties
    public Cut Cut { get; private set; } = null!;
    public Professor Professor { get; private set; } = null!;
    public ModuleSubject ModuleSubject { get; private set; } = null!;
    public Domain.Entities.Modules.Module Module { get; private set; } = null!;
    public Program Program { get; private set; } = null!;
    public Period Period { get; private set; } = null!;
    public ICollection<EvaluationSession> EvaluationSessions { get; private set; } = new List<EvaluationSession>();

    private CutSummary()
    {
        CutId = default!;
        ProfessorId = default!;
        ModuleSubjectId = default!;
        ModuleId = default!;
        ProgramId = default!;
        PeriodId = default!;
    }

    private CutSummary(
        CutSummaryId id,
        CutId cutId,
        ProfessorId professorId,
        ModuleSubjectId moduleSubjectId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CutSummaryValue summary,
        decimal averageScore, // New parameter
        int totalEvaluations, // New parameter
        string averageScoresByCategoryJson, // New parameter
        int totalTokens = 0)
        : base(id)
    {
        CutId = cutId;
        ProfessorId = professorId;
        ModuleSubjectId = moduleSubjectId;
        ModuleId = moduleId;
        ProgramId = programId;
        PeriodId = periodId;
        Summary = summary;
        AverageScore = averageScore; // Assign new property
        TotalEvaluations = totalEvaluations; // Assign new property
        AverageScoresByCategoryJson = averageScoresByCategoryJson; // Assign new property
        TotalTokens = totalTokens;
        CreatedAt = DateTime.UtcNow;
    }

    public static ErrorOr<CutSummary> Create(
        CutSummaryId id,
        CutId cutId,
        ProfessorId professorId,
        ModuleSubjectId moduleSubjectId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        string summary,
        decimal averageScore, // New parameter
        int totalEvaluations, // New parameter
        Dictionary<string, decimal> averageScoresByCategory, // New parameter
        int totalTokens = 0)
    {
        var summaryResult = CutSummaryValue.CreateWithValidation(summary);
        if (summaryResult.IsError)
        {
            return summaryResult.Errors;
        }

        var averageScoresByCategoryJson = JsonSerializer.Serialize(averageScoresByCategory); // Serialize to JSON

        var cutSummary = new CutSummary(
            id,
            cutId,
            professorId,
            moduleSubjectId,
            moduleId,
            programId,
            periodId,
            summaryResult.Value,
            averageScore,
            totalEvaluations,
            averageScoresByCategoryJson,
            totalTokens);

        return cutSummary;
    }

    public ErrorOr<Success> UpdateSummary(string summary)
    {
        var summaryResult = CutSummaryValue.CreateWithValidation(summary);
        if (summaryResult.IsError)
        {
            return summaryResult.Errors;
        }

        Summary = summaryResult.Value;

        return Result.Success;
    }

    public void AddTokens(int tokens)
    {
        TotalTokens += tokens;
    }

    // Propiedad para acceso al valor primitivo (necesario para EF Core)
    public string SummaryValue => Summary?.Value ?? string.Empty;

    // Helper to deserialize AverageScoresByCategoryJson
    public Dictionary<string, decimal> GetAverageScoresByCategory()
    {
        if (string.IsNullOrEmpty(AverageScoresByCategoryJson))
        {
            return new Dictionary<string, decimal>();
        }
        return JsonSerializer.Deserialize<Dictionary<string, decimal>>(AverageScoresByCategoryJson) ?? new Dictionary<string, decimal>();
    }
}

