using Domain.Entities.Students;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.WhatsApp;
using Domain.Primitives;

namespace Domain.Entities.Telegram;

public sealed class TelegramMessage : AggregateRoot<TelegramMessageId>
{
    public int? TelegramMessageIdValue { get; private set; }
    public long ChatId { get; private set; }
    public MessageDirection Direction { get; private set; }
    public MessageType Type { get; private set; }
    public string? Content { get; private set; }
    public MessageStatus Status { get; private set; }
    public string? ErrorCode { get; private set; }
    public string? ErrorMessage { get; private set; }
    public StudentId? StudentId { get; private set; }
    public EvaluationSessionId? EvaluationSessionId { get; private set; }
    public int RetryCount { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? SentAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }
    public DateTime? ReadAt { get; private set; }

    // Navegación
    public Student? Student { get; private set; }
    public EvaluationSession? EvaluationSession { get; private set; }

    private TelegramMessage()
    {
    }

    private TelegramMessage(
        TelegramMessageId id,
        long chatId,
        MessageDirection direction,
        MessageType type,
        string? content,
        StudentId? studentId,
        EvaluationSessionId? evaluationSessionId)
        : base(id)
    {
        ChatId = chatId;
        Direction = direction;
        Type = type;
        Content = content;
        StudentId = studentId;
        EvaluationSessionId = evaluationSessionId;
        Status = direction == MessageDirection.Outbound ? MessageStatus.Queued : MessageStatus.Delivered;
        RetryCount = 0;
        CreatedAt = DateTime.UtcNow;
    }

    public static TelegramMessage CreateOutbound(
        long chatId,
        MessageType type,
        string content,
        StudentId? studentId = null,
        EvaluationSessionId? evaluationSessionId = null)
    {
        return new TelegramMessage(
            TelegramMessageId.New(),
            chatId,
            MessageDirection.Outbound,
            type,
            content,
            studentId,
            evaluationSessionId);
    }

    public static TelegramMessage CreateInbound(
        int telegramMessageId,
        long chatId,
        MessageType type,
        string content,
        StudentId? studentId = null,
        EvaluationSessionId? evaluationSessionId = null)
    {
        var message = new TelegramMessage(
            TelegramMessageId.New(),
            chatId,
            MessageDirection.Inbound,
            type,
            content,
            studentId,
            evaluationSessionId);

        message.TelegramMessageIdValue = telegramMessageId;
        message.Status = MessageStatus.Delivered;
        message.DeliveredAt = DateTime.UtcNow;

        return message;
    }

    public void MarkAsSent(int telegramMessageId)
    {
        TelegramMessageIdValue = telegramMessageId;
        Status = MessageStatus.Sent;
        SentAt = DateTime.UtcNow;
    }

    public void MarkAsDelivered()
    {
        Status = MessageStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
    }

    public void MarkAsFailed(string errorCode, string errorMessage)
    {
        Status = MessageStatus.Failed;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }

    public void IncrementRetry()
    {
        RetryCount++;
    }

    public void AssociateStudent(StudentId studentId)
    {
        StudentId = studentId;
    }

    public void AssociateEvaluationSession(EvaluationSessionId evaluationSessionId)
    {
        EvaluationSessionId = evaluationSessionId;
    }
}
