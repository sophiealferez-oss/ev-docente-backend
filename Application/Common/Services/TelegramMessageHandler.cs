using Application.UseCase.Evaluations.AnswerBaseQuestion;
using Application.UseCase.Evaluations.AnswerCustomQuestion;
using Application.UseCase.Evaluations.GetNextEvaluationStep;
using Domain.Abstractions;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Students;
using Domain.Entities.Telegram;
using Domain.Entities.WhatsApp;
using Microsoft.Extensions.Logging;

namespace Application.Common.Services;

public class TelegramMessageHandler : ITelegramMessageHandler
{
    private readonly ISender _mediator;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IWhatsAppCommandOptions _commandOptions;
    private readonly ILogger<TelegramMessageHandler> _logger;

    private const int MinTextResponseLength = 10;
    private const int MaxTextResponseLength = 1000;
    private const int MinRating = 1;
    private const int MaxRating = 5;

    public TelegramMessageHandler(
        ISender mediator,
        IEvaluationSessionRepository evaluationSessionRepository,
        IWhatsAppCommandOptions commandOptions,
        ILogger<TelegramMessageHandler> logger)
    {
        _mediator = mediator;
        _evaluationSessionRepository = evaluationSessionRepository;
        _commandOptions = commandOptions;
        _logger = logger;
    }

    public async Task<ErrorOr<string>> HandleIncomingMessageAsync(
        TelegramConversation conversation,
        Student student,
        string messageContent,
        MessageType messageType,
        CancellationToken cancellationToken = default)
    {
        var content = messageContent?.Trim() ?? string.Empty;

        // Normalizar comandos de Telegram (quitar /)
        if (content.StartsWith("/"))
        {
            content = content.TrimStart('/').Split('@')[0]; // quitar /start@botname → start
        }

        _logger.LogInformation(
            "Telegram: Handling message for student {StudentId}, state: {State}, content: {Content}",
            student.Id.Value, conversation.State, content);

        // Verificar sesión de evaluación actual
        if (conversation.CurrentEvaluationSessionId != null)
        {
            var session = await _evaluationSessionRepository.GetByIdAsync(
                conversation.CurrentEvaluationSessionId,
                cancellationToken);

            if (session != null)
            {
                if (session.Status == EvaluationSessionStatus.Completed)
                {
                    if (conversation.State != ConversationState.Completed)
                        conversation.Complete();

                    var pendingSession = await _evaluationSessionRepository.GetCurrentSessionForStudent(student.Id);
                    if (pendingSession != null && pendingSession.Status != EvaluationSessionStatus.Completed)
                    {
                        conversation.Reset();
                        return await HandleIdleStateAsync(conversation, student, content, cancellationToken);
                    }

                    return "Ya completaste tu evaluación anterior. ¡Gracias por tu participación!\n\nTe notificaremos cuando haya una nueva evaluación disponible.";
                }

                var accessValidation = session.ValidateAccess(DateTime.UtcNow);
                if (accessValidation.IsError)
                {
                    var availableSession = await _evaluationSessionRepository.GetCurrentSessionForStudent(student.Id);
                    if (availableSession != null && availableSession.Id != session.Id)
                    {
                        conversation.Reset();
                        return await HandleIdleStateAsync(conversation, student, content, cancellationToken);
                    }
                    return "No tienes evaluaciones disponibles en este momento. Te notificaremos cuando haya una disponible.";
                }
            }
        }

        // Comandos globales
        if (_commandOptions.IsHelpCommand(content) || content.Equals("ayuda", StringComparison.OrdinalIgnoreCase))
            return GetHelpMessage();

        if (_commandOptions.IsCancelCommand(content) || content.Equals("cancelar", StringComparison.OrdinalIgnoreCase))
            return await HandleCancelCommandAsync(conversation, cancellationToken);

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
            _ => Error.Failure("Telegram.UnknownState", "Estado de conversación desconocido")
        };
    }

    #region State Handlers

    private async Task<ErrorOr<string>> HandleIdleStateAsync(
        TelegramConversation conversation, Student student, string content, CancellationToken ct)
    {
        if (_commandOptions.IsStartCommand(content) || content.Equals("start", StringComparison.OrdinalIgnoreCase)
            || content.Equals("iniciar", StringComparison.OrdinalIgnoreCase))
            return await StartEvaluationDirectlyAsync(conversation, student, ct);

        var pendingSession = await _evaluationSessionRepository.GetCurrentSessionForStudent(student.Id);
        if (pendingSession == null)
            return "No tienes evaluaciones pendientes en este momento. Te notificaremos cuando haya una disponible.";

        var totalQuestions = await GetTotalQuestionsForSessionAsync(pendingSession, ct);
        conversation.StartEvaluation(pendingSession.Id, totalQuestions, pendingSession.ScheduleExpiresAt ?? DateTime.UtcNow.AddDays(7));
        return await GetNextQuestionAsync(conversation, student, pendingSession, ct);
    }

    private async Task<ErrorOr<string>> StartEvaluationDirectlyAsync(
        TelegramConversation conversation, Student student, CancellationToken ct)
    {
        var pendingSession = await _evaluationSessionRepository.GetCurrentSessionForStudent(student.Id);
        if (pendingSession == null)
            return "No tienes evaluaciones pendientes en este momento. Te notificaremos cuando haya una disponible.";

        var totalQuestions = await GetTotalQuestionsForSessionAsync(pendingSession, ct);
        conversation.StartEvaluation(pendingSession.Id, totalQuestions, pendingSession.ScheduleExpiresAt ?? DateTime.UtcNow.AddDays(7));
        return await GetNextQuestionAsync(conversation, student, pendingSession, ct);
    }

    private async Task<ErrorOr<string>> HandleAwaitingStartAsync(
        TelegramConversation conversation, Student student, string content, CancellationToken ct)
    {
        if (_commandOptions.IsCancelCommand(content))
            return await HandleCancelCommandAsync(conversation, ct);

        if (conversation.CurrentEvaluationSessionId == null)
            return await StartEvaluationDirectlyAsync(conversation, student, ct);

        var session = await _evaluationSessionRepository.GetByIdAsync(conversation.CurrentEvaluationSessionId, ct);
        if (session == null)
        {
            conversation.Reset();
            return "La evaluación ya no está disponible. Te notificaremos cuando haya una nueva.";
        }

        var totalQuestions = await GetTotalQuestionsForSessionAsync(session, ct);
        conversation.StartEvaluation(session.Id, totalQuestions, session.ScheduleExpiresAt ?? DateTime.UtcNow.AddDays(7));
        return await GetNextQuestionAsync(conversation, student, session, ct);
    }

    private async Task<ErrorOr<string>> HandleInEvaluationStateAsync(
        TelegramConversation conversation, Student student, string content, CancellationToken ct)
    {
        if (conversation.CurrentEvaluationSessionId == null)
        {
            conversation.Reset();
            return "Ocurrió un error. Escribe /start para reiniciar.";
        }

        var session = await _evaluationSessionRepository.GetByIdAsync(conversation.CurrentEvaluationSessionId, ct);
        if (session == null)
        {
            conversation.Reset();
            return "La evaluación ya no está disponible. Te notificaremos cuando haya una nueva.";
        }

        return await GetNextQuestionAsync(conversation, student, session, ct);
    }

    private async Task<ErrorOr<string>> HandleAwaitingRatingAsync(
        TelegramConversation conversation, Student student, string content, CancellationToken ct)
    {
        if (!TryParseRating(content, out var rating))
        {
            return $"Por favor responde con un número del {MinRating} al {MaxRating}.\n\n" +
                   "1 = Muy deficiente\n2 = Deficiente\n3 = Regular\n4 = Bueno\n5 = Excelente";
        }

        if (conversation.CurrentEvaluationSessionId == null || conversation.CurrentQuestionId == null)
        {
            conversation.Reset();
            return "Ocurrió un error. Escribe /start para reiniciar.";
        }

        var answerResult = await _mediator.Send(new AnswerBaseQuestionCommand(
            conversation.CurrentEvaluationSessionId.Value,
            conversation.CurrentQuestionId.Value,
            rating, null), ct);

        if (answerResult.IsError)
        {
            _logger.LogError("Error registrando rating: {Errors}",
                string.Join(", ", answerResult.Errors.Select(e => e.Description)));
            return "Ocurrió un error al registrar tu respuesta. Intenta de nuevo.";
        }

        var session = await _evaluationSessionRepository.GetByIdAsync(conversation.CurrentEvaluationSessionId, ct);
        return await GetNextQuestionAsync(conversation, student, session!, ct);
    }

    private async Task<ErrorOr<string>> HandleAwaitingTextAsync(
        TelegramConversation conversation, Student student, string content, CancellationToken ct)
    {
        if (content.Length < MinTextResponseLength)
            return $"Tu respuesta es muy corta. Escribe al menos {MinTextResponseLength} caracteres.";

        if (content.Length > MaxTextResponseLength)
            return $"Tu respuesta es muy larga. Máximo {MaxTextResponseLength} caracteres.";

        if (conversation.CurrentEvaluationSessionId == null || conversation.CurrentQuestionId == null)
        {
            conversation.Reset();
            return "Ocurrió un error. Escribe /start para reiniciar.";
        }

        ErrorOr<Guid> answerResult;
        if (conversation.CurrentQuestionType == "Base")
        {
            answerResult = await _mediator.Send(new AnswerBaseQuestionCommand(
                conversation.CurrentEvaluationSessionId.Value,
                conversation.CurrentQuestionId.Value,
                null, content), ct);
        }
        else
        {
            answerResult = await _mediator.Send(new AnswerCustomQuestionCommand(
                conversation.CurrentEvaluationSessionId.Value,
                conversation.CurrentQuestionId.Value,
                content), ct);
        }

        if (answerResult.IsError)
        {
            _logger.LogError("Error registrando texto: {Errors}",
                string.Join(", ", answerResult.Errors.Select(e => e.Description)));
            return "Ocurrió un error al registrar tu respuesta. Intenta de nuevo.";
        }

        var session = await _evaluationSessionRepository.GetByIdAsync(conversation.CurrentEvaluationSessionId, ct);
        return await GetNextQuestionAsync(conversation, student, session!, ct);
    }

    private async Task<ErrorOr<string>> HandleCompletedStateAsync(
        TelegramConversation conversation, Student student, CancellationToken ct)
    {
        var pendingSession = await _evaluationSessionRepository.GetCurrentSessionForStudent(student.Id);
        if (pendingSession != null && pendingSession.Status != EvaluationSessionStatus.Completed)
        {
            conversation.Reset();
            return await HandleIdleStateAsync(conversation, student, string.Empty, ct);
        }

        return "Ya completaste tu evaluación. ¡Gracias por tu participación!\n\nTe notificaremos cuando haya una nueva evaluación disponible.";
    }

    private ErrorOr<string> HandleCancelledState() =>
        "Tu evaluación fue cancelada. Escribe /start para retomarla.";

    private ErrorOr<string> HandleExpiredState() =>
        "El período de evaluación ha terminado. Te notificaremos cuando haya una nueva evaluación disponible.";

    #endregion

    #region Helpers

    private Task<ErrorOr<string>> HandleCancelCommandAsync(TelegramConversation conversation, CancellationToken ct)
    {
        if (conversation.State == ConversationState.Idle ||
            conversation.State == ConversationState.Completed ||
            conversation.State == ConversationState.Cancelled)
            return Task.FromResult<ErrorOr<string>>("No hay ninguna evaluación en progreso para cancelar.");

        conversation.Cancel();
        return Task.FromResult<ErrorOr<string>>(
            "Evaluación cancelada. Puedes retomarla escribiendo /start\n\nTu progreso se ha guardado.");
    }

    private async Task<ErrorOr<string>> GetNextQuestionAsync(
        TelegramConversation conversation, Student student, EvaluationSession session, CancellationToken ct)
    {
        var nextStepResult = await _mediator.Send(new GetNextEvaluationStepQuery(
            student.Id.Value, session.Id.Value), ct);

        if (nextStepResult.IsError)
        {
            _logger.LogError("Error obteniendo siguiente paso: {Errors}",
                string.Join(", ", nextStepResult.Errors.Select(e => e.Description)));
            return "Ocurrió un error al obtener la siguiente pregunta. Intenta de nuevo.";
        }

        var step = nextStepResult.Value;

        if (step.EvaluationStatus == "COMPLETED")
        {
            conversation.Complete();
            return "🎉 ¡Gracias por completar la evaluación!\n\n" +
                   $"{step.Summary ?? "Evaluación completada exitosamente."}\n\n" +
                   "Tu opinión es muy importante para mejorar la calidad educativa.";
        }

        var inputTypeLower = step.InputType?.ToLowerInvariant();
        var isRating = inputTypeLower == "rating" || inputTypeLower == "score";

        if (step.QuestionId.HasValue)
        {
            conversation.SetCurrentQuestion(step.QuestionId.Value, step.QuestionType ?? "Base", isRating);
        }

        var progressText = $"📝 Pregunta {conversation.QuestionIndex} de {conversation.TotalQuestions}\n\n";
        var questionText = step.Statement ?? "Pregunta no disponible";

        if (isRating)
            return progressText + questionText + "\n\n[RATING]"; // Marker for controller to send inline keyboard
        else
            return progressText + questionText + "\n\nEscribe tu respuesta:";
    }

    private Task<int> GetTotalQuestionsForSessionAsync(EvaluationSession session, CancellationToken ct)
    {
        return Task.FromResult(8);
    }

    private static bool TryParseRating(string content, out int rating)
    {
        rating = 0;
        if (int.TryParse(content.Trim(), out rating))
            return rating >= MinRating && rating <= MaxRating;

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

    private string GetHelpMessage() =>
        "📋 Comandos disponibles:\n\n" +
        "• /start - Comenzar evaluación\n" +
        "• /cancelar - Pausar la evaluación\n" +
        "• /ayuda - Ver este mensaje\n\n" +
        "Durante la evaluación:\n" +
        "• Para preguntas de calificación, usa los botones o escribe 1-5\n" +
        "• Para preguntas abiertas, escribe tu respuesta\n\n" +
        "Tu progreso se guarda automáticamente.";

    #endregion
}
