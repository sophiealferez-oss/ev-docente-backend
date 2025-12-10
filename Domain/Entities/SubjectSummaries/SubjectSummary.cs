using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.Modules;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.Professors;
using Domain.Entities.CutSummaries;
using Domain.Primitives;
using Domain.ValueObjects;
using ErrorOr;

namespace Domain.Entities.SubjectSummaries;

public sealed class SubjectSummary : AggregateRoot<SubjectSummaryId>
{
    public ModuleSubjectId ModuleSubjectId { get; private set; }
    public ProfessorId ProfessorId { get; private set; }
    public ModuleId ModuleId { get; private set; }
    public ProgramId ProgramId { get; private set; }
    public PeriodId PeriodId { get; private set; }
    public CutSummaryId? CutSummary1Id { get; private set; }
    public CutSummaryId? CutSummary2Id { get; private set; }
    public CutSummaryId? CutSummary3Id { get; private set; }
    public SubjectFinalSummaryValue FinalSummary { get; private set; } = null!;
    public int TotalTokens { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Navigation properties
    public ModuleSubject ModuleSubject { get; private set; } = null!;
    public Professor Professor { get; private set; } = null!;
    public Domain.Entities.Modules.Module Module { get; private set; } = null!;
    public Program Program { get; private set; } = null!;
    public Period Period { get; private set; } = null!;
    public CutSummary? CutSummary1 { get; private set; }
    public CutSummary? CutSummary2 { get; private set; }
    public CutSummary? CutSummary3 { get; private set; }

    private SubjectSummary()
    {
        ModuleSubjectId = default!;
        ProfessorId = default!;
        ModuleId = default!;
        ProgramId = default!;
        PeriodId = default!;
    }

    private SubjectSummary(
        SubjectSummaryId id,
        ModuleSubjectId moduleSubjectId,
        ProfessorId professorId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CutSummaryId? cutSummary1Id,
        CutSummaryId? cutSummary2Id,
        CutSummaryId? cutSummary3Id,
        SubjectFinalSummaryValue finalSummary,
        int totalTokens = 0)
        : base(id)
    {
        ModuleSubjectId = moduleSubjectId;
        ProfessorId = professorId;
        ModuleId = moduleId;
        ProgramId = programId;
        PeriodId = periodId;
        CutSummary1Id = cutSummary1Id;
        CutSummary2Id = cutSummary2Id;
        CutSummary3Id = cutSummary3Id;
        FinalSummary = finalSummary;
        TotalTokens = totalTokens;
        CreatedAt = DateTime.UtcNow;
    }

    public static ErrorOr<SubjectSummary> Create(
        SubjectSummaryId id,
        ModuleSubjectId moduleSubjectId,
        ProfessorId professorId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        CutSummaryId? cutSummary1Id,
        CutSummaryId? cutSummary2Id,
        CutSummaryId? cutSummary3Id,
        string finalSummary,
        int totalTokens = 0)
    {
        var summaryResult = SubjectFinalSummaryValue.CreateWithValidation(finalSummary);
        if (summaryResult.IsError)
        {
            return summaryResult.Errors;
        }

        var subjectSummary = new SubjectSummary(
            id,
            moduleSubjectId,
            professorId,
            moduleId,
            programId,
            periodId,
            cutSummary1Id,
            cutSummary2Id,
            cutSummary3Id,
            summaryResult.Value,
            totalTokens);

        return subjectSummary;
    }

    public ErrorOr<Success> UpdateFinalSummary(string finalSummary)
    {
        var summaryResult = SubjectFinalSummaryValue.CreateWithValidation(finalSummary);
        if (summaryResult.IsError)
        {
            return summaryResult.Errors;
        }

        FinalSummary = summaryResult.Value;

        return Result.Success;
    }

    public void SetCutSummaries(CutSummaryId? cutSummary1Id, CutSummaryId? cutSummary2Id, CutSummaryId? cutSummary3Id)
    {
        CutSummary1Id = cutSummary1Id;
        CutSummary2Id = cutSummary2Id;
        CutSummary3Id = cutSummary3Id;
    }

    public void AddTokens(int tokens)
    {
        TotalTokens += tokens;
    }

    // Propiedad para acceso al valor primitivo (necesario para EF Core)
    public string FinalSummaryValue => FinalSummary?.Value ?? string.Empty;
}

