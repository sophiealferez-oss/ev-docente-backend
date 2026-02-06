using Domain.Entities.Students;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.BaseQuestions;
using Domain.Entities.CustomQuestions;
using Domain.Primitives;

namespace Domain.Entities.WhatsApp;

/// <summary>
/// Entidad que representa el estado de una conversación de WhatsApp
/// para el flujo de evaluación docente
/// </summary>
public sealed class WhatsAppConversation : AggregateRoot<WhatsAppConversationId>
{
    /// <summary>
    /// Número de teléfono del usuario (formato internacional sin +)
    /// </summary>
    public string PhoneNumber { get; private set; }
    
    /// <summary>
    /// ID del estudiante asociado
    /// </summary>
    public StudentId? StudentId { get; private set; }
    
    /// <summary>
    /// ID de la sesión de evaluación actual
    /// </summary>
    public EvaluationSessionId? CurrentEvaluationSessionId { get; private set; }
    
    /// <summary>
    /// Estado actual de la conversación
    /// </summary>
    public ConversationState State { get; private set; }
    
    /// <summary>
    /// ID de la pregunta actual (BaseQuestion o CustomQuestion)
    /// </summary>
    public Guid? CurrentQuestionId { get; private set; }
    
    /// <summary>
    /// Tipo de la pregunta actual (Base o Custom)
    /// </summary>
    public string? CurrentQuestionType { get; private set; }
    
    /// <summary>
    /// Índice de la pregunta actual (para mostrar progreso)
    /// </summary>
    public int QuestionIndex { get; private set; }
    
    /// <summary>
    /// Total de preguntas en la evaluación actual
    /// </summary>
    public int TotalQuestions { get; private set; }
    
    /// <summary>
    /// Fecha de inicio de la conversación
    /// </summary>
    public DateTime? ConversationStartedAt { get; private set; }
    
    /// <summary>
    /// Fecha del último mensaje
    /// </summary>
    public DateTime? LastMessageAt { get; private set; }
    
    /// <summary>
    /// Fecha de expiración de la ventana de 24h de Meta
    /// </summary>
    public DateTime? MetaWindowExpiresAt { get; private set; }
    
    /// <summary>
    /// Fecha de expiración de la evaluación
    /// </summary>
    public DateTime? EvaluationExpiresAt { get; private set; }
    
    /// <summary>
    /// Fecha de creación
    /// </summary>
    public DateTime CreatedAt { get; private set; }
    
    /// <summary>
    /// Fecha de última actualización
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    // === Campos temporales de auto-registro ===

    /// <summary>
    /// Nombre completo proporcionado durante el auto-registro
    /// </summary>
    public string? RegistrationFullName { get; private set; }

    /// <summary>
    /// Documento proporcionado durante el auto-registro
    /// </summary>
    public string? RegistrationDocument { get; private set; }

    /// <summary>
    /// ID del ModuleSubject seleccionado por match semántico durante el auto-registro
    /// </summary>
    public Guid? RegistrationModuleSubjectId { get; private set; }

    /// <summary>
    /// Nombre de la materia seleccionada (para mostrar en confirmación)
    /// </summary>
    public string? RegistrationSubjectName { get; private set; }

    /// <summary>
    /// Nombre del programa de la materia seleccionada
    /// </summary>
    public string? RegistrationProgramName { get; private set; }

    // Navegación
    public Student? Student { get; private set; }
    public EvaluationSession? CurrentEvaluationSession { get; private set; }

    // Constructor privado para EF Core
    private WhatsAppConversation()
    {
        PhoneNumber = string.Empty;
    }

    private WhatsAppConversation(
        WhatsAppConversationId id,
        string phoneNumber,
        StudentId? studentId = null)
        : base(id)
    {
        PhoneNumber = NormalizePhoneNumber(phoneNumber);
        StudentId = studentId;
        State = ConversationState.Idle;
        QuestionIndex = 0;
        TotalQuestions = 0;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Crea una nueva conversación
    /// </summary>
    public static WhatsAppConversation Create(string phoneNumber, StudentId? studentId = null)
    {
        return new WhatsAppConversation(
            WhatsAppConversationId.New(),
            phoneNumber,
            studentId);
    }

    /// <summary>
    /// Asocia un estudiante a la conversación
    /// </summary>
    public void AssociateStudent(StudentId studentId)
    {
        StudentId = studentId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Inicia una sesión de evaluación
    /// </summary>
    public void StartEvaluation(
        EvaluationSessionId evaluationSessionId, 
        int totalQuestions,
        DateTime evaluationExpiresAt)
    {
        CurrentEvaluationSessionId = evaluationSessionId;
        State = ConversationState.InEvaluation;
        QuestionIndex = 0;
        TotalQuestions = totalQuestions;
        EvaluationExpiresAt = evaluationExpiresAt;
        ConversationStartedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Establece la pregunta actual que está esperando respuesta
    /// </summary>
    public void SetCurrentQuestion(Guid questionId, string questionType, bool isRating)
    {
        CurrentQuestionId = questionId;
        CurrentQuestionType = questionType;
        State = isRating ? ConversationState.AwaitingRating : ConversationState.AwaitingText;
        QuestionIndex++;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Establece el estado de esperando inicio
    /// </summary>
    public void SetAwaitingStart(EvaluationSessionId evaluationSessionId, DateTime evaluationExpiresAt)
    {
        CurrentEvaluationSessionId = evaluationSessionId;
        State = ConversationState.AwaitingStart;
        EvaluationExpiresAt = evaluationExpiresAt;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Actualiza la fecha del último mensaje y la ventana de 24h
    /// </summary>
    public void UpdateLastMessage()
    {
        LastMessageAt = DateTime.UtcNow;
        MetaWindowExpiresAt = DateTime.UtcNow.AddHours(24);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marca la evaluación como completada
    /// </summary>
    public void Complete()
    {
        State = ConversationState.Completed;
        CurrentQuestionId = null;
        CurrentQuestionType = null;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marca la conversación como cancelada
    /// </summary>
    public void Cancel()
    {
        State = ConversationState.Cancelled;
        CurrentQuestionId = null;
        CurrentQuestionType = null;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marca la conversación como expirada
    /// </summary>
    public void Expire()
    {
        State = ConversationState.Expired;
        CurrentQuestionId = null;
        CurrentQuestionType = null;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reinicia la conversación para una nueva evaluación
    /// </summary>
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

    /// <summary>
    /// Verifica si la ventana de 24h de Meta está activa
    /// </summary>
    public bool IsMetaWindowActive()
    {
        return MetaWindowExpiresAt.HasValue && MetaWindowExpiresAt.Value > DateTime.UtcNow;
    }

    /// <summary>
    /// Verifica si la evaluación ha expirado
    /// </summary>
    public bool IsEvaluationExpired()
    {
        return EvaluationExpiresAt.HasValue && EvaluationExpiresAt.Value < DateTime.UtcNow;
    }

    /// <summary>
    /// Verifica si puede recibir mensajes de texto libre (dentro de ventana 24h)
    /// </summary>
    public bool CanSendFreeFormMessage()
    {
        return IsMetaWindowActive();
    }

    // === Métodos de auto-registro ===

    /// <summary>
    /// Inicia el flujo de auto-registro
    /// </summary>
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

    /// <summary>
    /// Establece el nombre del estudiante y avanza al siguiente paso
    /// </summary>
    public void SetRegistrationName(string fullName)
    {
        RegistrationFullName = fullName;
        State = ConversationState.AwaitingRegistrationDocument;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Establece el documento del estudiante y avanza al siguiente paso
    /// </summary>
    public void SetRegistrationDocument(string document)
    {
        RegistrationDocument = document;
        State = ConversationState.AwaitingRegistrationSubject;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Establece la materia seleccionada por match semántico y pide confirmación
    /// </summary>
    public void SetRegistrationSubjectMatch(Guid moduleSubjectId, string subjectName, string programName)
    {
        RegistrationModuleSubjectId = moduleSubjectId;
        RegistrationSubjectName = subjectName;
        RegistrationProgramName = programName;
        State = ConversationState.AwaitingRegistrationConfirmation;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Completa el registro y resetea los campos temporales
    /// </summary>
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

    /// <summary>
    /// Cancela el registro y vuelve a estado idle
    /// </summary>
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

    /// <summary>
    /// Normaliza el número de teléfono al formato internacional sin +
    /// </summary>
    private static string NormalizePhoneNumber(string phoneNumber)
    {
        var normalized = phoneNumber.Replace(" ", "").Replace("-", "").Replace("+", "");
        
        if (normalized.Length == 10)
        {
            normalized = "57" + normalized;
        }
        
        return normalized;
    }
}
