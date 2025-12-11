using Application.UseCase.Evaluations.AnswerBaseQuestion;
using Application.UseCase.Evaluations.AnswerCustomQuestion;
using Application.UseCase.Evaluations.GetNextEvaluationStep;
using Domain.Abstractions;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Students;
using Domain.Entities.WhatsApp;
using Microsoft.Extensions.Logging;

namespace Application.Common.Services;

/// <summary>
/// Implementación del handler de mensajes de WhatsApp para el flujo de evaluación
/// </summary>
public class WhatsAppMessageHandler : IWhatsAppMessageHandler
{
    private readonly ISender _mediator;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IWhatsAppCommandOptions _commandOptions;
    private readonly ILogger<WhatsAppMessageHandler> _logger;

    // Constantes para validación
    private const int MinTextResponseLength = 10;
    private const int MaxTextResponseLength = 1000;
    private const int MinRating = 1;
    private const int MaxRating = 5;

    public WhatsAppMessageHandler(
        ISender mediator,
        IEvaluationSessionRepository evaluationSessionRepository,
        IWhatsAppCommandOptions commandOptions,
        ILogger<WhatsAppMessageHandler> logger)
    {
        _mediator = mediator;
        _evaluationSessionRepository = evaluationSessionRepository;
        _commandOptions = commandOptions;
        _logger = logger;
    }

    public async Task<ErrorOr<string>> HandleIncomingMessageAsync(
        WhatsAppConversation conversation,
        Student student,
        string messageContent,
        MessageType messageType,
        CancellationToken cancellationToken = default)
    {
        var content = messageContent?.Trim() ?? string.Empty;

        _logger.LogInformation(
            "Handling message for student {StudentId}, conversation state: {State}",
            student.Id.Value, conversation.State);

        // FUENTE DE VERDAD: Verificar primero el estado de EvaluationSession
        // Si hay una sesión asociada, verificar si está disponible
        if (conversation.CurrentEvaluationSessionId != null)
        {
            var session = await _evaluationSessionRepository.GetByIdAsync(
                conversation.CurrentEvaluationSessionId, 
                cancellationToken);
            
            if (session != null)
            {
                // Si la sesión está completada, buscar otra
                if (session.Status == EvaluationSessionStatus.Completed)
                {
                    if (conversation.State != ConversationState.Completed)
                    {
                        conversation.Complete();
                    }
                    
                    // Buscar si hay una nueva evaluación pendiente
                    var pendingSession = await _evaluationSessionRepository.GetCurrentSessionForStudent(student.Id);
                    if (pendingSession != null && pendingSession.Status != EvaluationSessionStatus.Completed)
                    {
                        conversation.Reset();
                        return await HandleIdleStateAsync(conversation, student, content, cancellationToken);
                    }
                    
                    return "Ya completaste tu evaluación anterior. ¡Gracias por tu participación!\n\n" +
                           "Te notificaremos cuando haya una nueva evaluación disponible.";
                }
                
                // Validar si la sesión está dentro de su ventana de tiempo
                var accessValidation = session.ValidateAccess(DateTime.UtcNow);
                if (accessValidation.IsError)
                {
                    _logger.LogWarning(
                        "Sesión {SessionId} no disponible: {Error}. Buscando otra sesión disponible.",
                        session.Id.Value, accessValidation.Errors.First().Description);
                    
                    // La sesión actual no está disponible, buscar otra
                    var availableSession = await _evaluationSessionRepository.GetCurrentSessionForStudent(student.Id);
                    if (availableSession != null && availableSession.Id != session.Id)
                    {
                        _logger.LogInformation(
                            "Cambiando de sesión {OldSessionId} a {NewSessionId}",
                            session.Id.Value, availableSession.Id.Value);
                        
                        // Resetear y usar la nueva sesión
                        conversation.Reset();
                        return await HandleIdleStateAsync(conversation, student, content, cancellationToken);
                    }
                    
                    // No hay otra sesión disponible
                    return "No tienes evaluaciones disponibles en este momento. Te notificaremos cuando haya una disponible.";
                }
            }
        }

        // Verificar comandos globales primero
        if (_commandOptions.IsHelpCommand(content))
        {
            return GetHelpMessage();
        }

        if (_commandOptions.IsCancelCommand(content))
        {
            return await HandleCancelCommandAsync(conversation, cancellationToken);
        }

        // Procesar según el estado de la conversación
        return conversation.State switch
        {
            ConversationState.Idle => await HandleIdleStateAsync(conversation, student, content, cancellationToken),
            ConversationState.AwaitingStart => await HandleAwaitingStartAsync(conversation, student, content, cancellationToken),
            ConversationState.InEvaluation => await HandleInEvaluationStateAsync(conversation, student, content, cancellationToken),
            ConversationState.AwaitingRating => await HandleAwaitingRatingAsync(conversation, student, content, cancellationToken),
            ConversationState.AwaitingText => await HandleAwaitingTextAsync(conversation, student, content, cancellationToken),
            ConversationState.Completed => await HandleCompletedStateAsync(conversation, student, cancellationToken),
            ConversationState.Cancelled => HandleCancelledState(),
            ConversationState.Expired => HandleExpiredState(),
            _ => Error.Failure("WhatsApp.UnknownState", "Estado de conversación desconocido")
        };
    }

    #region State Handlers

    private async Task<ErrorOr<string>> HandleIdleStateAsync(
        WhatsAppConversation conversation,
        Student student,
        string content,
        CancellationToken cancellationToken)
    {
        // Si el usuario escribió INICIAR o 1 directamente, iniciar la evaluación
        if (_commandOptions.IsStartCommand(content))
        {
            return await StartEvaluationDirectlyAsync(conversation, student, cancellationToken);
        }

        // Buscar evaluaciones pendientes para el estudiante
        var pendingSession = await _evaluationSessionRepository.GetCurrentSessionForStudent(student.Id);

        if (pendingSession == null)
        {
            return "No tienes evaluaciones pendientes en este momento. Te notificaremos cuando haya una disponible.";
        }

        // Si ya recibió el template y respondió cualquier cosa, iniciar directamente
        // (El template ya tiene toda la info, no necesita volver a mostrarla)
        var totalQuestions = await GetTotalQuestionsForSessionAsync(pendingSession, cancellationToken);
        conversation.StartEvaluation(
            pendingSession.Id,
            totalQuestions,
            pendingSession.ScheduleExpiresAt ?? DateTime.UtcNow.AddDays(7));

        // Obtener la primera pregunta directamente
        return await GetNextQuestionAsync(conversation, student, pendingSession, cancellationToken);
    }

    private async Task<ErrorOr<string>> StartEvaluationDirectlyAsync(
        WhatsAppConversation conversation,
        Student student,
        CancellationToken cancellationToken)
    {
        var pendingSession = await _evaluationSessionRepository.GetCurrentSessionForStudent(student.Id);

        if (pendingSession == null)
        {
            return "No tienes evaluaciones pendientes en este momento. Te notificaremos cuando haya una disponible.";
        }

        var totalQuestions = await GetTotalQuestionsForSessionAsync(pendingSession, cancellationToken);
        conversation.StartEvaluation(
            pendingSession.Id,
            totalQuestions,
            pendingSession.ScheduleExpiresAt ?? DateTime.UtcNow.AddDays(7));

        // Obtener la primera pregunta directamente
        return await GetNextQuestionAsync(conversation, student, pendingSession, cancellationToken);
    }

    private async Task<ErrorOr<string>> HandleAwaitingStartAsync(
        WhatsAppConversation conversation,
        Student student,
        string content,
        CancellationToken cancellationToken)
    {
        // Aceptar cualquier respuesta para iniciar (ya que el template ya explicó todo)
        // Solo verificar comandos especiales
        if (_commandOptions.IsCancelCommand(content))
        {
            return await HandleCancelCommandAsync(conversation, cancellationToken);
        }

        if (conversation.CurrentEvaluationSessionId == null)
        {
            // Intentar buscar sesión pendiente
            return await StartEvaluationDirectlyAsync(conversation, student, cancellationToken);
        }

        // Iniciar la evaluación
        var session = await _evaluationSessionRepository.GetByIdAsync(
            conversation.CurrentEvaluationSessionId,
            cancellationToken);

        if (session == null)
        {
            conversation.Reset();
            return "La evaluación ya no está disponible. Te notificaremos cuando haya una nueva.";
        }

        var totalQuestions = await GetTotalQuestionsForSessionAsync(session, cancellationToken);
        conversation.StartEvaluation(
            session.Id,
            totalQuestions,
            session.ScheduleExpiresAt ?? DateTime.UtcNow.AddDays(7));

        // Obtener la primera pregunta
        return await GetNextQuestionAsync(conversation, student, session, cancellationToken);
    }

    private async Task<ErrorOr<string>> HandleInEvaluationStateAsync(
        WhatsAppConversation conversation,
        Student student,
        string content,
        CancellationToken cancellationToken)
    {
        // Estado InEvaluation significa que la evaluación está en curso
        // pero aún no se ha establecido qué tipo de respuesta espera (rating o texto)
        // Esto puede pasar si hubo un error o si el flujo se interrumpió
        
        if (conversation.CurrentEvaluationSessionId == null)
        {
            conversation.Reset();
            return "Ocurrió un error. Por favor, escribe cualquier mensaje para reiniciar.";
        }

        var session = await _evaluationSessionRepository.GetByIdAsync(
            conversation.CurrentEvaluationSessionId,
            cancellationToken);

        if (session == null)
        {
            conversation.Reset();
            return "La evaluación ya no está disponible. Te notificaremos cuando haya una nueva.";
        }

        // Intentar obtener la siguiente pregunta
        return await GetNextQuestionAsync(conversation, student, session, cancellationToken);
    }

    private async Task<ErrorOr<string>> HandleAwaitingRatingAsync(
        WhatsAppConversation conversation,
        Student student,
        string content,
        CancellationToken cancellationToken)
    {
        // Validar que sea un número del 1 al 5
        if (!TryParseRating(content, out var rating))
        {
            return $"Por favor responde con un número del {MinRating} al {MaxRating}.\n\n" +
                   $"1 = Muy deficiente\n2 = Deficiente\n3 = Regular\n4 = Bueno\n5 = Excelente";
        }

        if (conversation.CurrentEvaluationSessionId == null || conversation.CurrentQuestionId == null)
        {
            conversation.Reset();
            return "Ocurrió un error. Por favor, escribe cualquier mensaje para reiniciar.";
        }

        // Registrar la respuesta
        var answerResult = await _mediator.Send(new AnswerBaseQuestionCommand(
            conversation.CurrentEvaluationSessionId.Value,
            conversation.CurrentQuestionId.Value,
            rating,
            null), cancellationToken);

        if (answerResult.IsError)
        {
            _logger.LogError("Error registrando respuesta de rating: {Errors}",
                string.Join(", ", answerResult.Errors.Select(e => e.Description)));
            return "Ocurrió un error al registrar tu respuesta. Por favor, intenta de nuevo.";
        }

        // Obtener la siguiente pregunta
        var session = await _evaluationSessionRepository.GetByIdAsync(
            conversation.CurrentEvaluationSessionId,
            cancellationToken);

        return await GetNextQuestionAsync(conversation, student, session!, cancellationToken);
    }

    private async Task<ErrorOr<string>> HandleAwaitingTextAsync(
        WhatsAppConversation conversation,
        Student student,
        string content,
        CancellationToken cancellationToken)
    {
        // Validar longitud del texto
        if (content.Length < MinTextResponseLength)
        {
            return $"Tu respuesta es muy corta. Por favor, escribe al menos {MinTextResponseLength} caracteres.";
        }

        if (content.Length > MaxTextResponseLength)
        {
            return $"Tu respuesta es muy larga. Por favor, escribe máximo {MaxTextResponseLength} caracteres.";
        }

        if (conversation.CurrentEvaluationSessionId == null || conversation.CurrentQuestionId == null)
        {
            conversation.Reset();
            return "Ocurrió un error. Por favor, escribe cualquier mensaje para reiniciar.";
        }

        // Determinar si es una pregunta base con texto o una pregunta custom
        ErrorOr<Guid> answerResult;

        if (conversation.CurrentQuestionType == "Base")
        {
            answerResult = await _mediator.Send(new AnswerBaseQuestionCommand(
                conversation.CurrentEvaluationSessionId.Value,
                conversation.CurrentQuestionId.Value,
                null,
                content), cancellationToken);
        }
        else // Custom
        {
            answerResult = await _mediator.Send(new AnswerCustomQuestionCommand(
                conversation.CurrentEvaluationSessionId.Value,
                conversation.CurrentQuestionId.Value,
                content), cancellationToken);
        }

        if (answerResult.IsError)
        {
            _logger.LogError("Error registrando respuesta de texto: {Errors}",
                string.Join(", ", answerResult.Errors.Select(e => e.Description)));
            return "Ocurrió un error al registrar tu respuesta. Por favor, intenta de nuevo.";
        }

        // Obtener la siguiente pregunta
        var session = await _evaluationSessionRepository.GetByIdAsync(
            conversation.CurrentEvaluationSessionId,
            cancellationToken);

        return await GetNextQuestionAsync(conversation, student, session!, cancellationToken);
    }

    private async Task<ErrorOr<string>> HandleCompletedStateAsync(
        WhatsAppConversation conversation,
        Student student,
        CancellationToken cancellationToken)
    {
        // Buscar si hay una nueva evaluación pendiente (fuente de verdad: EvaluationSession.Status)
        var pendingSession = await _evaluationSessionRepository.GetCurrentSessionForStudent(student.Id);
        
        if (pendingSession != null && pendingSession.Status != EvaluationSessionStatus.Completed)
        {
            // Hay una nueva evaluación, resetear la conversación e iniciar
            conversation.Reset();
            return await HandleIdleStateAsync(conversation, student, string.Empty, cancellationToken);
        }
        
        return "Ya completaste tu evaluación. ¡Gracias por tu participación!\n\n" +
               "Te notificaremos cuando haya una nueva evaluación disponible.";
    }

    private ErrorOr<string> HandleCancelledState()
    {
        return "Tu evaluación fue cancelada. Si deseas retomarla, escribe cualquier mensaje.";
    }

    private ErrorOr<string> HandleExpiredState()
    {
        return "El período de evaluación ha terminado. Te notificaremos cuando haya una nueva evaluación disponible.";
    }

    #endregion

    #region Helper Methods

    private Task<ErrorOr<string>> HandleCancelCommandAsync(
        WhatsAppConversation conversation,
        CancellationToken cancellationToken)
    {
        if (conversation.State == ConversationState.Idle ||
            conversation.State == ConversationState.Completed ||
            conversation.State == ConversationState.Cancelled)
        {
            return Task.FromResult<ErrorOr<string>>("No hay ninguna evaluación en progreso para cancelar.");
        }

        conversation.Cancel();
        return Task.FromResult<ErrorOr<string>>(
            "Evaluación cancelada. Puedes retomarla más tarde escribiendo cualquier mensaje.\n\n" +
            "_Tu progreso se ha guardado._");
    }

    private async Task<ErrorOr<string>> GetNextQuestionAsync(
        WhatsAppConversation conversation,
        Student student,
        EvaluationSession session,
        CancellationToken cancellationToken)
    {
        var nextStepResult = await _mediator.Send(new GetNextEvaluationStepQuery(
            student.Id.Value,
            session.Id.Value), cancellationToken);

        if (nextStepResult.IsError)
        {
            _logger.LogError("Error obteniendo siguiente paso: {Errors}",
                string.Join(", ", nextStepResult.Errors.Select(e => e.Description)));
            return "Ocurrió un error al obtener la siguiente pregunta. Por favor, intenta de nuevo.";
        }

        var step = nextStepResult.Value;

        // Verificar si la evaluación está completa
        if (step.EvaluationStatus == "COMPLETED")
        {
            conversation.Complete();
            return "¡Gracias por completar la evaluación!\n\n" +
                   $"_Resumen: {step.Summary ?? "Evaluación completada exitosamente."}_\n\n" +
                   "Tu opinión es muy importante para mejorar la calidad educativa.";
        }

        // Check for both "rating" and "score" since the service returns "score"
        var inputTypeLower = step.InputType?.ToLowerInvariant();
        var isRating = inputTypeLower == "rating" || inputTypeLower == "score";

        // Configurar la siguiente pregunta
        if (step.QuestionId.HasValue)
        {
            conversation.SetCurrentQuestion(
                step.QuestionId.Value,
                step.QuestionType ?? "Base",
                isRating);
        }

        // Construir el mensaje de la pregunta
        var progressText = $"*Pregunta {conversation.QuestionIndex} de {conversation.TotalQuestions}*\n\n";
        var questionText = step.Statement ?? "Pregunta no disponible";

        if (isRating)
        {
            return progressText + questionText;
        }
        else
        {
            return progressText + questionText + "\n\n" +
                   "_Escribe tu respuesta:_";
        }
    }

    private Task<int> GetTotalQuestionsForSessionAsync(
        EvaluationSession session,
        CancellationToken cancellationToken)
    {
        // Por ahora retornamos un estimado. En producción, esto debería calcularse
        // basándose en las preguntas base activas + preguntas custom esperadas
        return Task.FromResult(8); // 5 preguntas base + ~3 preguntas custom promedio
    }

    private static bool TryParseRating(string content, out int rating)
    {
        rating = 0;

        // Intentar parsear número directamente
        if (int.TryParse(content.Trim(), out rating))
        {
            return rating >= MinRating && rating <= MaxRating;
        }

        // Intentar mapear palabras clave
        rating = content.ToLowerInvariant().Trim() switch
        {
            "uno" or "1" => 1,
            "dos" or "2" => 2,
            "tres" or "3" => 3,
            "cuatro" or "4" => 4,
            "cinco" or "5" => 5,
            "excelente" or "muy bueno" => 5,
            "bueno" or "bien" => 4,
            "regular" or "normal" => 3,
            "malo" or "deficiente" => 2,
            "muy malo" or "pésimo" => 1,
            _ => 0
        };

        return rating >= MinRating && rating <= MaxRating;
    }

    private string GetHelpMessage()
    {
        return "*Comandos disponibles:*\n\n" +
               "• *INICIAR* o *1* - Comenzar evaluación\n" +
               "• *CANCELAR* - Pausar la evaluación actual\n" +
               "• *AYUDA* - Ver este mensaje\n\n" +
               "*Durante la evaluación:*\n" +
               "• Para preguntas de calificación, responde con un número del 1 al 5\n" +
               "• Para preguntas abiertas, escribe tu respuesta libremente\n\n" +
               "_Tu progreso se guarda automáticamente._";
    }

    #endregion
}
