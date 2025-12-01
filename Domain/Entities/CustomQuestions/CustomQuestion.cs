using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.Professors;
using Domain.Entities.EvaluationSessions;
using Domain.Primitives;
using Domain.ValueObjects.Texts;
using ErrorOr;
using Domain.DomainErrors;

namespace Domain.Entities.CustomQuestions;

public sealed class CustomQuestion : AggregateRoot<CustomQuestionId>
{
    public BaseQuestionAnswerId BaseQuestionAnswerId { get; private set; }
    public EvaluationSessionId EvaluationSessionId { get; private set; }
    public ProfessorId? ProfessorId { get; private set; }
    public CustomQuestionText StatementCustom { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public BaseQuestionAnswer BaseQuestionAnswer { get; private set; } = null!;
    public Professor? Professor { get; private set; }
    public EvaluationSession EvaluationSession { get; private set; } = null!;

    private CustomQuestion() {
        BaseQuestionAnswerId = default!;
        EvaluationSessionId = default!;
        StatementCustom = null!;
    }

    private CustomQuestion(
        CustomQuestionId id,
        BaseQuestionAnswerId baseQuestionAnswerId,
        EvaluationSessionId evaluationSessionId,
        ProfessorId? professorId,
        CustomQuestionText statementCustom)
        : base(id)
    {
        BaseQuestionAnswerId = baseQuestionAnswerId;
        EvaluationSessionId = evaluationSessionId;
        ProfessorId = professorId;
        StatementCustom = statementCustom;
        CreatedAt = DateTime.UtcNow;
        IsDeleted = false;
    }

    public static ErrorOr<CustomQuestion> Create(
        CustomQuestionId id,
        BaseQuestionAnswerId baseQuestionAnswerId,
        EvaluationSessionId evaluationSessionId,
        ProfessorId? professorId,
        string statementCustom)
    {
        var statementResult = CustomQuestionText.Create(statementCustom);
        if (statementResult.IsError)
        {
            return statementResult.Errors;
        }

        var customQuestion = new CustomQuestion(
            id,
            baseQuestionAnswerId,
            evaluationSessionId,
            professorId,
            statementResult.Value);

        return customQuestion;
    }

    public ErrorOr<Success> Update(string statementCustom)
    {
        var statementResult = CustomQuestionText.Create(statementCustom);
        if (statementResult.IsError)
        {
            return statementResult.Errors;
        }

        StatementCustom = statementResult.Value;

        return Result.Success;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    // Propiedad para acceso al valor primitivo (necesario para EF Core)
    public string StatementCustomValue => StatementCustom.Value;
}