namespace Application.UseCase.WhatsApp.Queries.GetConversationByPhone;

/// <summary>
/// Query para obtener el estado de una conversación por número de teléfono
/// </summary>
public record GetConversationByPhoneQuery(string PhoneNumber) : IRequest<ErrorOr<ConversationStateResponse>>;

/// <summary>
/// Respuesta con el estado de la conversación
/// </summary>
public record ConversationStateResponse(
    Guid Id,
    string PhoneNumber,
    string State,
    Guid? StudentId,
    string? StudentName,
    Guid? CurrentEvaluationSessionId,
    string? ProfessorName,
    string? SubjectName,
    int QuestionIndex,
    int TotalQuestions,
    Guid? CurrentQuestionId,
    string? CurrentQuestionType,
    DateTime? LastMessageAt,
    DateTime? MetaWindowExpiresAt,
    DateTime? EvaluationExpiresAt,
    DateTime CreatedAt,
    bool IsMetaWindowActive,
    bool IsEvaluationActive
);
