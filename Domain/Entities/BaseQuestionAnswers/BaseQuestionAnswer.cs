using Domain.DomainEvents.BaseQuestionAnswer;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.BaseQuestions;
using Domain.Primitives;
using Domain.ValueObjects;
using ErrorOr;
using Domain.DomainErrors;

namespace Domain.Entities.BaseQuestionAnswers;

public sealed class BaseQuestionAnswer : AggregateRoot<BaseQuestionAnswerId>
{
    public EvaluationSessionId EvaluationSessionId { get; private set; }
    public BaseQuestionId BaseQuestionId { get; private set; }
    public Score? Score { get; private set; }
    public StudentAnswerText StudentAnswer { get; private set; } = null!;
    public DateTime AnsweredAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public BaseQuestion BaseQuestion { get; private set; } = null!;

    private BaseQuestionAnswer() {
        EvaluationSessionId = default!;
        BaseQuestionId = default!;
        StudentAnswer = null!;
    }

    private BaseQuestionAnswer(
        BaseQuestionAnswerId id,
        EvaluationSessionId evaluationSessionId,
        BaseQuestionId baseQuestionId,
        Score? score,
        StudentAnswerText studentAnswer)
        : base(id)
    {
        EvaluationSessionId = evaluationSessionId;
        BaseQuestionId = baseQuestionId;
        Score = score;
        StudentAnswer = studentAnswer;
        AnsweredAt = DateTime.UtcNow;
        IsDeleted = false;

        AddDomainEvent(new BaseQuestionAnswerCreatedDomainEvent(id, evaluationSessionId, score?.Value, studentAnswer?.Value));
    }

    public static ErrorOr<BaseQuestionAnswer> Create(
        BaseQuestionAnswerId id,
        EvaluationSessionId evaluationSessionId,
        BaseQuestionId baseQuestionId,
        Score? score,
        StudentAnswerText studentAnswer)
    {
        // Validar que al menos uno de los dos campos esté presente
        if (score == null && (studentAnswer == null || string.IsNullOrEmpty(studentAnswer.Value)))
        {
            return Error.Validation("BaseQuestionAnswer.MissingFields", "Either score or studentAnswer must be provided.");
        }

        var baseQuestionAnswer = new BaseQuestionAnswer(
            id,
            evaluationSessionId,
            baseQuestionId,
            score,
            studentAnswer);

        return baseQuestionAnswer;
    }

    public ErrorOr<Success> Update(Score? score, StudentAnswerText studentAnswer)
    {
        // Validar que al menos uno de los dos campos esté presente
        if (score == null && (studentAnswer == null || string.IsNullOrEmpty(studentAnswer.Value)))
        {
            return Error.Validation("BaseQuestionAnswer.MissingFields", "Either score or studentAnswer must be provided.");
        }

        Score = score;
        StudentAnswer = studentAnswer;

        return Result.Success;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    // Propiedades para acceso a valores primitivos (necesarios para EF Core)
    public decimal? ScoreValue => Score?.Value;
    public string StudentAnswerValue => StudentAnswer?.Value ?? string.Empty;
}
