using Application.Common.Services;
using Application.UseCase.Students.Commands.Create;
using Application.UseCase.StudentEnrollments.Commands.Create;
using Domain.Abstractions;
using Domain.Entities.Students;
using Domain.Entities.Telegram;
using Domain.Entities.WhatsApp;
using Domain.Entities.ModuleSubjects;
using Infrastructure.Services.Telegram;
using Infrastructure.Services.Telegram.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TelegramController : BaseController
{
    private readonly ISender _sender;
    private readonly ITelegramService _telegramService;
    private readonly ITelegramMessageHandler _messageHandler;
    private readonly ITelegramMessageRepository _messageRepository;
    private readonly ITelegramConversationRepository _conversationRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TelegramOptions _options;
    private readonly ILogger<TelegramController> _logger;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public TelegramController(
        ISender sender,
        ITelegramService telegramService,
        ITelegramMessageHandler messageHandler,
        ITelegramMessageRepository messageRepository,
        ITelegramConversationRepository conversationRepository,
        IStudentRepository studentRepository,
        IUnitOfWork unitOfWork,
        IOptions<TelegramOptions> options,
        ILogger<TelegramController> logger,
        IServiceScopeFactory serviceScopeFactory)
    {
        _sender = sender;
        _telegramService = telegramService;
        _messageHandler = messageHandler;
        _messageRepository = messageRepository;
        _conversationRepository = conversationRepository;
        _studentRepository = studentRepository;
        _unitOfWork = unitOfWork;
        _options = options.Value;
        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
    }

    /// <summary>
    /// Webhook endpoint for Telegram Bot API updates
    /// </summary>
    [HttpPost("webhook")]
    public IActionResult ReceiveWebhook([FromBody] TelegramUpdate update)
    {
        _logger.LogInformation("Telegram webhook received update_id: {UpdateId}", update.UpdateId);

        var scopeFactory = _serviceScopeFactory;

        _ = Task.Run(async () =>
        {
            using var scope = scopeFactory.CreateScope();
            try
            {
                var services = scope.ServiceProvider;
                await ProcessUpdateAsync(update, services);
            }
            catch (Exception ex)
            {
                var logger = scope.ServiceProvider.GetService<ILogger<TelegramController>>();
                logger?.LogError(ex, "Error processing Telegram update {UpdateId}", update.UpdateId);
            }
        });

        return Ok();
    }

    /// <summary>
    /// Set webhook URL for Telegram
    /// </summary>
    [HttpPost("set-webhook")]
    public async Task<IActionResult> SetWebhook([FromBody] SetTelegramWebhookRequest? request = null)
    {
        var url = request?.Url ?? _options.WebhookUrl;
        if (string.IsNullOrEmpty(url))
            return BadRequest(new { error = "Webhook URL is required. Provide in body or set TELEGRAM_WEBHOOK_URL env var." });

        var result = await _telegramService.SetWebhookAsync(url);
        return result.Match(
            success => Ok(new { success = true, webhookUrl = url }),
            errors => Problem(errors));
    }

    /// <summary>
    /// Delete webhook (for switching to polling mode)
    /// </summary>
    [HttpDelete("webhook")]
    public async Task<IActionResult> DeleteWebhook()
    {
        var result = await _telegramService.DeleteWebhookAsync();
        return result.Match(
            success => Ok(new { success = true, message = "Webhook deleted" }),
            errors => Problem(errors));
    }

    /// <summary>
    /// Send a test message to a chat
    /// </summary>
    [HttpPost("send-test")]
    public async Task<IActionResult> SendTestMessage([FromBody] SendTelegramTestRequest request)
    {
        var result = await _telegramService.SendTextMessageAsync(request.ChatId, request.Message);
        return result.Match(
            messageId => Ok(new { success = true, messageId }),
            errors => Problem(errors));
    }

    /// <summary>
    /// Get conversation state for a chat
    /// </summary>
    [HttpGet("conversation/{chatId:long}")]
    public async Task<IActionResult> GetConversation(long chatId)
    {
        var conversation = await _conversationRepository.GetByChatIdAsync(chatId);
        if (conversation == null)
            return NotFound(new { error = "Conversación no encontrada" });

        return Ok(new
        {
            id = conversation.Id.Value,
            chatId = conversation.ChatId,
            username = conversation.Username,
            firstName = conversation.FirstName,
            state = conversation.State.ToString(),
            studentId = conversation.StudentId?.Value,
            currentEvaluationSessionId = conversation.CurrentEvaluationSessionId?.Value,
            questionIndex = conversation.QuestionIndex,
            totalQuestions = conversation.TotalQuestions,
            lastMessageAt = conversation.LastMessageAt,
            createdAt = conversation.CreatedAt
        });
    }

    /// <summary>
    /// Get message history for a student via Telegram
    /// </summary>
    [HttpGet("messages/{studentId:guid}")]
    public async Task<IActionResult> GetMessages(Guid studentId, [FromQuery] int limit = 50)
    {
        var messages = await _messageRepository.GetByStudentIdAsync(new StudentId(studentId), limit);
        return Ok(messages.Select(m => new
        {
            id = m.Id.Value,
            telegramMessageId = m.TelegramMessageIdValue,
            chatId = m.ChatId,
            direction = m.Direction.ToString(),
            type = m.Type.ToString(),
            content = m.Content,
            status = m.Status.ToString(),
            createdAt = m.CreatedAt
        }));
    }

    /// <summary>
    /// Health check for Telegram bot configuration
    /// </summary>
    [HttpGet("health")]
    public IActionResult HealthCheck()
    {
        return Ok(new
        {
            configured = _options.IsConfigured(),
            botToken = !string.IsNullOrEmpty(_options.BotToken) ? $"SET (length: {_options.BotToken.Length})" : "NOT SET",
            webhookUrl = _options.WebhookUrl ?? "NOT SET",
            botLink = "https://t.me/evaluacion_docente_iudc_bot"
        });
    }

    #region Private Processing Methods

    private async Task ProcessUpdateAsync(TelegramUpdate update, IServiceProvider services)
    {
        var telegramService = services.GetRequiredService<ITelegramService>();
        var conversationRepo = services.GetRequiredService<ITelegramConversationRepository>();
        var messageRepo = services.GetRequiredService<ITelegramMessageRepository>();
        var studentRepo = services.GetRequiredService<IStudentRepository>();
        var unitOfWork = services.GetRequiredService<IUnitOfWork>();
        var messageHandler = services.GetRequiredService<ITelegramMessageHandler>();
        var logger = services.GetRequiredService<ILogger<TelegramController>>();

        long chatId;
        string? username;
        string? firstName;
        string messageContent;
        int? incomingMessageId = null;
        string? callbackQueryId = null;

        if (update.CallbackQuery != null)
        {
            // Callback from inline keyboard (rating buttons)
            chatId = update.CallbackQuery.Message?.Chat.Id ?? update.CallbackQuery.From?.Id ?? 0;
            username = update.CallbackQuery.From?.Username;
            firstName = update.CallbackQuery.From?.FirstName;
            messageContent = update.CallbackQuery.Data ?? string.Empty;
            callbackQueryId = update.CallbackQuery.Id;
            incomingMessageId = update.CallbackQuery.Message?.MessageId;

            // Answer callback to remove loading state
            await telegramService.AnswerCallbackQueryAsync(callbackQueryId, $"Seleccionaste: {messageContent}");
        }
        else if (update.Message?.Text != null)
        {
            // Regular text message
            chatId = update.Message.Chat.Id;
            username = update.Message.From?.Username;
            firstName = update.Message.From?.FirstName ?? update.Message.Chat.FirstName;
            messageContent = update.Message.Text;
            incomingMessageId = update.Message.MessageId;
        }
        else
        {
            logger.LogInformation("Ignoring non-text Telegram update");
            return;
        }

        if (chatId == 0)
        {
            logger.LogWarning("Could not determine chatId from update");
            return;
        }

        logger.LogInformation("Processing Telegram message from chatId={ChatId}, user={Username}: {Content}",
            chatId, username, messageContent);

        // Save inbound message
        if (incomingMessageId.HasValue)
        {
            var exists = await messageRepo.ExistsByTelegramMessageIdAsync(incomingMessageId.Value);
            if (exists)
            {
                logger.LogInformation("Duplicate message {MessageId}, skipping", incomingMessageId.Value);
                return;
            }
        }

        // Get or create conversation
        var conversation = await conversationRepo.GetOrCreateAsync(chatId, username, firstName);
        conversation.UpdateLastMessage();

        // Create inbound message record
        var inboundMessage = TelegramMessage.CreateInbound(
            incomingMessageId ?? 0, chatId, MessageType.Text, messageContent);

        // Find student by Telegram username or by conversation association
        Student? student = null;
        if (conversation.StudentId != null)
        {
            student = await studentRepo.GetById(conversation.StudentId);
        }

        if (student == null && !string.IsNullOrEmpty(username))
        {
            // Try to find student by phone number matching Telegram username
            // or other matching logic — for now, check by conversation
        }

        if (student != null)
        {
            inboundMessage.AssociateStudent(student.Id);
            if (conversation.CurrentEvaluationSessionId != null)
                inboundMessage.AssociateEvaluationSession(conversation.CurrentEvaluationSessionId);
        }

        messageRepo.Add(inboundMessage);

        string responseText;

        if (student == null)
        {
            // Auto-registration flow
            responseText = await HandleRegistrationFlowAsync(
                conversation, messageContent, services, logger);
        }
        else
        {
            // Evaluation flow
            var result = await messageHandler.HandleIncomingMessageAsync(
                conversation, student, messageContent, MessageType.Text);

            responseText = result.IsError
                ? string.Join("\n", result.Errors.Select(e => e.Description))
                : result.Value;
        }

        // Send response — check if we need inline keyboard for ratings
        int? sentMessageId = null;

        if (responseText.Contains("[RATING]"))
        {
            var cleanText = responseText.Replace("[RATING]", "").Trim();
            var keyboard = new List<List<(string Text, string CallbackData)>>
            {
                new()
                {
                    ("1 ⭐", "1"),
                    ("2 ⭐", "2"),
                    ("3 ⭐", "3"),
                    ("4 ⭐", "4"),
                    ("5 ⭐", "5")
                }
            };

            var sendResult = await telegramService.SendInlineKeyboardAsync(chatId, cleanText, keyboard);
            if (!sendResult.IsError) sentMessageId = sendResult.Value;
        }
        else
        {
            var sendResult = await telegramService.SendTextMessageAsync(chatId, responseText);
            if (!sendResult.IsError) sentMessageId = sendResult.Value;
        }

        // Save outbound message
        var outboundMessage = TelegramMessage.CreateOutbound(
            chatId, MessageType.Text, responseText,
            student?.Id, conversation.CurrentEvaluationSessionId);

        if (sentMessageId.HasValue)
            outboundMessage.MarkAsSent(sentMessageId.Value);

        messageRepo.Add(outboundMessage);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<string> HandleRegistrationFlowAsync(
        TelegramConversation conversation,
        string content,
        IServiceProvider services,
        ILogger logger)
    {
        var normalizedContent = content.Trim();

        // Normalize Telegram commands
        if (normalizedContent.StartsWith("/"))
            normalizedContent = normalizedContent.TrimStart('/').Split('@')[0];

        switch (conversation.State)
        {
            case ConversationState.Idle:
                conversation.StartRegistration();
                return "¡Hola! Bienvenido al sistema de Evaluación Docente de la Universitaria de Colombia.\n\n" +
                       "Para comenzar, necesito registrarte.\n\n" +
                       "Por favor, escribe tu nombre completo:";

            case ConversationState.AwaitingRegistrationName:
                if (normalizedContent.Length < 3)
                    return "El nombre es muy corto. Por favor, escribe tu nombre completo:";

                conversation.SetRegistrationName(normalizedContent);
                return $"Perfecto, {normalizedContent}.\n\nAhora escribe tu número de documento (cédula):";

            case ConversationState.AwaitingRegistrationDocument:
                if (normalizedContent.Length < 5 || !normalizedContent.All(char.IsDigit))
                    return "El documento debe tener al menos 5 dígitos numéricos. Inténtalo de nuevo:";

                conversation.SetRegistrationDocument(normalizedContent);
                return "Excelente.\n\nAhora escribe el nombre de la materia que deseas evaluar:";

            case ConversationState.AwaitingRegistrationSubject:
                try
                {
                    var openAiService = services.GetRequiredService<IOpenAIService>();
                    var moduleSubjectRepo = services.GetRequiredService<IModuleSubjectRepository>();

                    var allModuleSubjects = await moduleSubjectRepo.GetAll()
                        .Where(ms => !ms.IsDeleted)
                        .Include(ms => ms.Subject)
                        .Include(ms => ms.Module)
                            .ThenInclude(m => m.Period)
                                .ThenInclude(p => p.Program)
                        .ToListAsync();

                    if (!allModuleSubjects.Any())
                        return "No hay materias disponibles en el sistema. Contacta al administrador.";

                    var subjectOptions = allModuleSubjects
                        .Where(ms => ms.Subject != null && ms.Module?.Period?.Program != null)
                        .Select(ms => $"{ms.Subject!.Name} - {ms.Module!.Period!.Program!.Name}")
                        .Distinct()
                        .ToList();

                    if (!subjectOptions.Any())
                        return "No hay materias configuradas. Contacta al administrador.";

                    var matchResult = await openAiService.MatchSubjectByName(normalizedContent, subjectOptions);

                    if (matchResult.IsError)
                    {
                        return "No pude encontrar una materia que coincida. Intenta con otro nombre:";
                    }

                    var matched = allModuleSubjects.FirstOrDefault(ms =>
                        ms.Subject != null && ms.Module?.Period?.Program != null &&
                        $"{ms.Subject.Name} - {ms.Module.Period.Program.Name}" == matchResult.Value);

                    if (matched == null)
                    {
                        return "No encontré esa materia. Intenta escribir el nombre de otra forma:";
                    }

                    var subjectName = matched.Subject!.Name ?? "Sin nombre";
                    var programName = matched.Module!.Period!.Program!.Name ?? "Sin programa";
                    conversation.SetRegistrationSubjectMatch(matched.Id.Value, subjectName, programName);

                    return $"Encontré esta materia:\n\n" +
                           $"📚 Materia: {subjectName}\n" +
                           $"🏫 Programa: {programName}\n\n" +
                           "¿Es correcta? Escribe SI para confirmar o NO para buscar otra:";
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error in subject matching");
                    return "Ocurrió un error al buscar la materia. Inténtalo de nuevo:";
                }

            case ConversationState.AwaitingRegistrationConfirmation:
                var upper = normalizedContent.ToUpperInvariant();
                if (upper == "SI" || upper == "SÍ" || upper == "YES" || upper == "CONFIRMAR")
                {
                    try
                    {
                        var mediator = services.GetRequiredService<ISender>();
                        var msRepo = services.GetRequiredService<IModuleSubjectRepository>();

                        // Create student (Document, PhoneNumber, FullName)
                        // Telegram users don't have phone - pass null to avoid unique constraint on empty string
                        var createStudentResult = await mediator.Send(new CreateStudentCommand(
                            conversation.RegistrationDocument ?? "",
                            null!,
                            conversation.RegistrationFullName));

                        if (createStudentResult.IsError)
                        {
                            logger.LogError("Error creating student: {Errors}",
                                string.Join(", ", createStudentResult.Errors.Select(e => e.Description)));
                            conversation.CancelRegistration();
                            return "Error al crear tu registro. Posiblemente ya estás registrado. Contacta al administrador.";
                        }

                        var studentId = createStudentResult.Value;
                        var newStudentId = new StudentId(studentId);

                        // Create enrollment if we have ModuleSubject
                        if (conversation.RegistrationModuleSubjectId.HasValue)
                        {
                            var moduleSubject = await msRepo.GetByIdAsync(
                                new ModuleSubjectId(conversation.RegistrationModuleSubjectId.Value));

                            if (moduleSubject != null)
                            {
                                var msWithRelations = await msRepo.GetAll()
                                    .Where(ms => ms.Id == moduleSubject.Id)
                                    .Include(ms => ms.Module)
                                        .ThenInclude(m => m.Period)
                                    .FirstOrDefaultAsync();

                                if (msWithRelations?.Module?.Period != null)
                                {
                                    var studentShiftRepo = services.GetRequiredService<IStudentShiftRepository>();
                                    var shifts = await studentShiftRepo.GetByStudentId(newStudentId);
                                    var studentShift = shifts.FirstOrDefault();

                                    if (studentShift != null)
                                    {
                                        await mediator.Send(new CreateStudentEnrollmentCommand(
                                            newStudentId.Value,
                                            msWithRelations.Module.Period.ProgramId.Value,
                                            msWithRelations.Module.PeriodId.Value,
                                            msWithRelations.ModuleId.Value,
                                            studentShift.Id.Value,
                                            msWithRelations.Id.Value));
                                    }
                                }
                            }
                        }

                        conversation.CompleteRegistration(newStudentId);

                        return "✅ ¡Registro completado!\n\n" +
                               "Ahora puedes evaluar a tus docentes.\n" +
                               "Escribe /start para comenzar tu evaluación.";
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error completing registration");
                        conversation.CancelRegistration();
                        return "Error al completar el registro. Contacta al administrador.";
                    }
                }
                else if (upper == "NO" || upper == "CANCELAR")
                {
                    conversation.SetRegistrationDocument(conversation.RegistrationDocument ?? "");
                    return "OK, escribe el nombre de la materia nuevamente:";
                }
                else
                {
                    return "Por favor responde SI para confirmar o NO para buscar otra materia:";
                }

            default:
                conversation.StartRegistration();
                return "¡Hola! Bienvenido al sistema de Evaluación Docente.\n\nPor favor, escribe tu nombre completo:";
        }
    }

    #endregion
}

#region Request DTOs
public record SendTelegramTestRequest(long ChatId, string Message);
public record SetTelegramWebhookRequest(string Url);
#endregion
