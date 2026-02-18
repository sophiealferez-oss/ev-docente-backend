using Domain.Entities.Students;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.WhatsApp;
using Domain.Primitives;

namespace Domain.Entities.Telegram;

public sealed class TelegramConversation : AggregateRoot<TelegramConversationId>
{
    public long ChatId { get; private set; }
    public string? Username { get; private set; }
    public string? FirstName { get; private set; }
    public StudentId? StudentId { get; private set; }
    public EvaluationSessionId? CurrentEvaluationSessionId { get; private set; }
    public ConversationState State { get; private set; }
    public Guid? CurrentQuestionId { get; private set; }
    public string? CurrentQuestionType { get; private set; }
    public int QuestionIndex { get; private set; }
    public int TotalQuestions { get; private set; }
    public DateTime? ConversationStartedAt { get; private set; }
    public DateTime? LastMessageAt { get; private set; }
    public DateTime? EvaluationExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Campos de auto-registro
    public string? RegistrationFullName { get; private set; }
    public string? RegistrationDocument { get; private set; }
    public Guid? RegistrationModuleSubjectId { get; private set; }
    public string? RegistrationSubjectName { get; private set; }
    public string? RegistrationProgramName { get; private set; }

    // Navegación
    public Student? Student { get; private set; }
    public EvaluationSession? CurrentEvaluationSession { get; private set; }

    private TelegramConversation()
    {
    }

    private TelegramConversation(
        TelegramConversationId id,
        long chatId,
        string? username,
        string? firstName,
        StudentId? studentId = null)
        : base(id)
    {
        ChatId = chatId;
        Username = username;
        FirstName = firstName;
        StudentId = studentId;
        State = ConversationState.Idle;
        QuestionIndex = 0;
        TotalQuestions = 0;
        CreatedAt = DateTime.UtcNow;
    }

    public static TelegramConversation Create(long chatId, string? username = null, string? firstName = null, StudentId? studentId = null)
    {
        return new TelegramConversation(
            TelegramConversationId.New(),
            chatId,
            username,
            firstName,
            studentId);
    }

    public void AssociateStudent(StudentId studentId)
    {
        StudentId = studentId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void StartEvaluation(EvaluationSessionId evaluationSessionId, int totalQuestions, DateTime evaluationExpiresAt)
    {
        CurrentEvaluationSessionId = evaluationSessionId;
        State = ConversationState.InEvaluation;
        QuestionIndex = 0;
        TotalQuestions = totalQuestions;
        EvaluationExpiresAt = evaluationExpiresAt;
        ConversationStartedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetCurrentQuestion(Guid questionId, string questionType, bool isRating)
    {
        CurrentQuestionId = questionId;
        CurrentQuestionType = questionType;
        State = isRating ? ConversationState.AwaitingRating : ConversationState.AwaitingText;
        QuestionIndex++;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetAwaitingStart(EvaluationSessionId evaluationSessionId, DateTime evaluationExpiresAt)
    {
        CurrentEvaluationSessionId = evaluationSessionId;
        State = ConversationState.AwaitingStart;
        EvaluationExpiresAt = evaluationExpiresAt;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateLastMessage()
    {
        LastMessageAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        State = ConversationState.Completed;
        CurrentQuestionId = null;
        CurrentQuestionType = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        State = ConversationState.Cancelled;
        CurrentQuestionId = null;
        CurrentQuestionType = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Expire()
    {
        State = ConversationState.Expired;
        CurrentQuestionId = null;
        CurrentQuestionType = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reset()
    {
        CurrentEvaluationSessionId = null;
        State = ConversationState.Idle;
        CurrentQuestionId = null;
        CurrentQuestionType = null;
        QuestionIndex = 0;
        TotalQuestions = 0;
        EvaluationExpiresAt = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsEvaluationExpired()
    {
        return EvaluationExpiresAt.HasValue && EvaluationExpiresAt.Value < DateTime.UtcNow;
    }

    // === Métodos de auto-registro ===

    public void StartRegistration()
    {
        State = ConversationState.AwaitingRegistrationName;
        RegistrationFullName = null;
        RegistrationDocument = null;
        RegistrationModuleSubjectId = null;
        RegistrationSubjectName = null;
        RegistrationProgramName = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetRegistrationName(string fullName)
    {
        RegistrationFullName = fullName;
        State = ConversationState.AwaitingRegistrationDocument;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetRegistrationDocument(string document)
    {
        RegistrationDocument = document;
        State = ConversationState.AwaitingRegistrationSubject;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetRegistrationSubjectMatch(Guid moduleSubjectId, string subjectName, string programName)
    {
        RegistrationModuleSubjectId = moduleSubjectId;
        RegistrationSubjectName = subjectName;
        RegistrationProgramName = programName;
        State = ConversationState.AwaitingRegistrationConfirmation;
        UpdatedAt = DateTime.UtcNow;
    }

    public void CompleteRegistration(StudentId studentId)
    {
        StudentId = studentId;
        State = ConversationState.Idle;
        RegistrationFullName = null;
        RegistrationDocument = null;
        RegistrationModuleSubjectId = null;
        RegistrationSubjectName = null;
        RegistrationProgramName = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void CancelRegistration()
    {
        State = ConversationState.Idle;
        RegistrationFullName = null;
        RegistrationDocument = null;
        RegistrationModuleSubjectId = null;
        RegistrationSubjectName = null;
        RegistrationProgramName = null;
        UpdatedAt = DateTime.UtcNow;
    }
}
