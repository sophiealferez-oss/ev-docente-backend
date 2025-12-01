using Domain.Entities.EvaluationSessions;
using Domain.Entities.CustomQuestions;
using Domain.Primitives;
using Domain.ValueObjects;
using ErrorOr;
using Domain.DomainErrors;

namespace Domain.Entities.CustomQuestionAnswers;

public sealed class CustomQuestionAnswer : AggregateRoot<CustomQuestionAnswerId>
{
    public EvaluationSessionId EvaluationSessionId { get; private set; }
    public CustomQuestionId CustomQuestionId { get; private set; }
    public StudentAnswerText StudentAnswer { get; private set; } = null!;
    public DateTime AnsweredAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public CustomQuestion CustomQuestion { get; private set; } = null!;

    private CustomQuestionAnswer() {
        EvaluationSessionId = default!;
        CustomQuestionId = default!;
        StudentAnswer = null!;
    }

    private CustomQuestionAnswer(
        CustomQuestionAnswerId id,
        EvaluationSessionId evaluationSessionId,
        CustomQuestionId customQuestionId,
        StudentAnswerText studentAnswer)
        : base(id)
    {
        EvaluationSessionId = evaluationSessionId;
        CustomQuestionId = customQuestionId;
        StudentAnswer = studentAnswer;
        AnsweredAt = DateTime.UtcNow;
        IsDeleted = false;
    }

    public static ErrorOr<CustomQuestionAnswer> Create(
        CustomQuestionAnswerId id,
        EvaluationSessionId evaluationSessionId,
        CustomQuestionId customQuestionId,
        string? studentAnswer)
    {
        var answerResult = StudentAnswerText.Create(studentAnswer ?? string.Empty);
        if (answerResult.IsError)
        {
            return answerResult.Errors;
        }

        var customQuestionAnswer = new CustomQuestionAnswer(
            id,
            evaluationSessionId,
            customQuestionId,
            answerResult.Value);

        return customQuestionAnswer;
    }

    public ErrorOr<Success> Update(string? studentAnswer)
    {
        var answerResult = StudentAnswerText.Create(studentAnswer ?? string.Empty);
        if (answerResult.IsError)
        {
            return answerResult.Errors;
        }

        StudentAnswer = answerResult.Value;

        return Result.Success;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    // Propiedad para acceso al valor primitivo (necesario para EF Core)
    public string StudentAnswerValue => StudentAnswer?.Value ?? string.Empty;
}