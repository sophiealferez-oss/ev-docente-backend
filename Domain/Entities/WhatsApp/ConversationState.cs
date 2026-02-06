namespace Domain.Entities.WhatsApp;

/// <summary>
/// Estado de la conversación de WhatsApp para el flujo de evaluación
/// </summary>
public enum ConversationState
{
    /// <summary>
    /// Sin conversación activa
    /// </summary>
    Idle,
    
    /// <summary>
    /// Esperando que el usuario inicie la evaluación (comando INICIAR)
    /// </summary>
    AwaitingStart,
    
    /// <summary>
    /// En proceso de evaluación
    /// </summary>
    InEvaluation,
    
    /// <summary>
    /// Esperando respuesta de rating (1-5)
    /// </summary>
    AwaitingRating,
    
    /// <summary>
    /// Esperando respuesta de texto (pregunta abierta o custom question)
    /// </summary>
    AwaitingText,
    
    /// <summary>
    /// Evaluación completada
    /// </summary>
    Completed,
    
    /// <summary>
    /// Evaluación cancelada por el usuario
    /// </summary>
    Cancelled,
    
    /// <summary>
    /// Conversación expirada (fuera de ventana de evaluación)
    /// </summary>
    Expired,

    /// <summary>
    /// Auto-registro: esperando nombre completo del estudiante
    /// </summary>
    AwaitingRegistrationName,

    /// <summary>
    /// Auto-registro: esperando número de documento del estudiante
    /// </summary>
    AwaitingRegistrationDocument,

    /// <summary>
    /// Auto-registro: esperando nombre de la materia (match semántico con IA)
    /// </summary>
    AwaitingRegistrationSubject,

    /// <summary>
    /// Auto-registro: esperando confirmación del match de materia
    /// </summary>
    AwaitingRegistrationConfirmation
}
