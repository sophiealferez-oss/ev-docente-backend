using Domain.Primitives;
using Domain.ValueObjects.Texts;
using ErrorOr;
using Domain.DomainErrors;

namespace Domain.Entities.BaseQuestions;

public sealed class BaseQuestion : AggregateRoot<BaseQuestionId>
{
    public BaseQuestionText Statement { get; private set; } = null!;
    public int Order { get; private set; }
    public QuestionType QuestionType { get; private set; }
    public int CutNumber { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    private BaseQuestion() {
        Statement = null!;
    }

    private BaseQuestion(BaseQuestionId id, BaseQuestionText statement, int order, QuestionType questionType, int cutNumber)
        : base(id)
    {
        Statement = statement;
        Order = order;
        QuestionType = questionType;
        CutNumber = cutNumber;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    // Constructor interno para Entity Framework Core
    internal BaseQuestion(BaseQuestionId id, string statement, int order, QuestionType questionType, int cutNumber)
        : this(id, BaseQuestionText.Create(statement).Value, order, questionType, cutNumber)
    {
    }

    public static ErrorOr<BaseQuestion> Create(BaseQuestionId id, string statement, int order, QuestionType questionType, int cutNumber)
    {
        var statementResult = BaseQuestionText.Create(statement);
        if (statementResult.IsError)
        {
            return statementResult.Errors;
        }

        var baseQuestion = new BaseQuestion(id, statementResult.Value, order, questionType, cutNumber);

        return baseQuestion;
    }

    public ErrorOr<Success> Update(string statement)
    {
        var statementResult = BaseQuestionText.Create(statement);
        if (statementResult.IsError)
        {
            return statementResult.Errors;
        }

        Statement = statementResult.Value;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    // Propiedad para acceso al valor primitivo (necesario para EF Core)
    public string StatementValue => Statement.Value;
}
