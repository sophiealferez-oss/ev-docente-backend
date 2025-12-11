using Application.Common.Services;
using Domain.Abstractions;
using Domain.Entities.Students;
using Domain.Entities.WhatsApp;
using Infrastructure.Services.WhatsApp;
using Infrastructure.Services.WhatsApp.DTOs;
using Microsoft.Extensions.Options;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WhatsAppController : BaseController
{
    private readonly ISender _sender;
    private readonly IWhatsAppService _whatsAppService;
    private readonly IWhatsAppMessageHandler _messageHandler;
    private readonly IWhatsAppMessageRepository _messageRepository;
    private readonly IWhatsAppConversationRepository _conversationRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly WhatsAppOptions _options;
    private readonly ILogger<WhatsAppController> _logger;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public WhatsAppController(
        ISender sender,
        IWhatsAppService whatsAppService,
        IWhatsAppMessageHandler messageHandler,
        IWhatsAppMessageRepository messageRepository,
        IWhatsAppConversationRepository conversationRepository,
        IStudentRepository studentRepository,
        IUnitOfWork unitOfWork,
        IOptions<WhatsAppOptions> options,
        ILogger<WhatsAppController> logger,
        IServiceScopeFactory serviceScopeFactory)
    {
        _sender = sender;
        _whatsAppService = whatsAppService;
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
    /// Webhook verification endpoint for Meta (GET)
    /// Meta calls this endpoint to verify the webhook configuration
    /// </summary>
    [HttpGet("webhook")]
    public IActionResult VerifyWebhook(
        [FromQuery(Name = "hub.mode")] string? mode,
        [FromQuery(Name = "hub.verify_token")] string? verifyToken,
        [FromQuery(Name = "hub.challenge")] string? challenge)
    {
        _logger.LogInformation(
            "Webhook verification request - Mode: {Mode}, Token: {Token}, Challenge: {Challenge}",
            mode, verifyToken, challenge);

        if (mode == "subscribe" && verifyToken == _options.WebhookVerifyToken)
        {
            _logger.LogInformation("Webhook verified successfully");
            return Ok(challenge);
        }

        _logger.LogWarning("Webhook verification failed - Invalid token or mode");
        return Forbid();
    }

    /// <summary>
    /// Webhook endpoint to receive messages and status updates from Meta (POST)
    /// Meta requiere respuesta 200 en menos de 5 segundos, por eso procesamos en background
    /// </summary>
    [HttpPost("webhook")]
    public IActionResult ReceiveWebhook([FromBody] WebhookPayload payload)
    {
        // Meta espera una respuesta 200 rápida, procesar async en un nuevo scope
        var scopeFactory = _serviceScopeFactory;
        
        _ = Task.Run(async () =>
        {
            // Crear un nuevo scope para tener un DbContext fresco
            using var scope = scopeFactory.CreateScope();
            var scopedServices = scope.ServiceProvider;
            
            try
            {
                var messageRepository = scopedServices.GetRequiredService<IWhatsAppMessageRepository>();
                var conversationRepository = scopedServices.GetRequiredService<IWhatsAppConversationRepository>();
                var studentRepository = scopedServices.GetRequiredService<IStudentRepository>();
                var unitOfWork = scopedServices.GetRequiredService<IUnitOfWork>();
                var whatsAppService = scopedServices.GetRequiredService<IWhatsAppService>();
                var messageHandler = scopedServices.GetRequiredService<IWhatsAppMessageHandler>();
                var logger = scopedServices.GetRequiredService<ILogger<WhatsAppController>>();

                await ProcessWebhookPayloadWithScopeAsync(
                    payload, 
                    messageRepository, 
                    conversationRepository, 
                    studentRepository, 
                    unitOfWork, 
                    whatsAppService, 
                    messageHandler,
                    logger);
            }
            catch (Exception ex)
            {
                var logger = scopedServices.GetService<ILogger<WhatsAppController>>();
                logger?.LogError(ex, "Error processing webhook payload");
            }
        });

        return Ok();
    }

    /// <summary>
    /// Sends a test message to a phone number
    /// </summary>
    [HttpPost("send-test")]
    public async Task<IActionResult> SendTestMessage([FromBody] SendTestMessageRequest request)
    {
        var result = await _whatsAppService.SendTextMessageAsync(
            request.PhoneNumber,
            request.Message);

        return result.Match(
            messageId => Ok(new { success = true, messageId }),
            errors => Problem(errors));
    }

    /// <summary>
    /// Sends an evaluation reminder to a specific student
    /// Busca automáticamente la sesión de evaluación pendiente del estudiante
    /// Template: ¡Hola {1}! Estamos haciendo cambios reales en la Universidad...
    /// {1} = Nombre estudiante, {2} = Nombre profesor, {3} = Nombre módulo, {4} = Nombre materia
    /// </summary>
    [HttpPost("send-reminder/{studentId:guid}")]
    public async Task<IActionResult> SendReminder(
        Guid studentId, 
        [FromBody] SendReminderRequest? request = null,
        [FromServices] IEvaluationSessionRepository evaluationSessionRepository = null!)
    {
        var student = await _studentRepository.GetById(new StudentId(studentId));
        if (student == null)
        {
            return NotFound(new { error = "Estudiante no encontrado" });
        }

        if (string.IsNullOrEmpty(student.PhoneNumber))
        {
            return BadRequest(new { error = "El estudiante no tiene número de teléfono registrado" });
        }

        // Buscar datos automáticamente de la sesión de evaluación pendiente
        string professorName = request?.ProfessorName ?? "tu docente";
        string moduleName = request?.ModuleName ?? "el módulo";
        string subjectName = request?.SubjectName ?? "la materia";

        // Si no se proporcionan datos en el request, buscar de la sesión pendiente
        if (string.IsNullOrEmpty(request?.ProfessorName) || 
            string.IsNullOrEmpty(request?.ModuleName) || 
            string.IsNullOrEmpty(request?.SubjectName))
        {
            var pendingSession = await evaluationSessionRepository.GetCurrentSessionForStudent(student.Id);
            if (pendingSession != null)
            {
                professorName = pendingSession.Professor?.FullName ?? professorName;
                moduleName = pendingSession.Module != null 
                    ? $"Módulo {pendingSession.Module.ModuleNumber}" 
                    : moduleName;
                subjectName = pendingSession.ModuleSubject?.Subject?.Name ?? subjectName;
                
                _logger.LogInformation(
                    "Found pending session for student {StudentId}: Professor={Professor}, Module={Module}, Subject={Subject}",
                    studentId, professorName, moduleName, subjectName);
            }
            else
            {
                _logger.LogWarning("No pending session found for student {StudentId}", studentId);
            }
        }

        var parameters = new Dictionary<string, string>
        {
            { "1", student.FullName ?? "Estudiante" },
            { "2", professorName },
            { "3", moduleName },
            { "4", subjectName }
        };

        _logger.LogInformation(
            "Sending reminder to {PhoneNumber} with params: {Params}",
            student.PhoneNumber,
            string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value}")));

        var result = await _whatsAppService.SendTemplateMessageAsync(
            student.PhoneNumber,
            _options.Templates.EvaluationReminder,
            parameters);

        return result.Match(
            messageId => Ok(new { 
                success = true, 
                messageId, 
                phoneNumber = student.PhoneNumber,
                professorName,
                moduleName,
                subjectName
            }),
            errors => Problem(errors));
    }

    /// <summary>
    /// Gets conversation state for a phone number (debug endpoint)
    /// </summary>
    [HttpGet("conversation/{phoneNumber}")]
    public async Task<IActionResult> GetConversation(string phoneNumber)
    {
        var conversation = await _conversationRepository.GetByPhoneNumberAsync(phoneNumber);
        if (conversation == null)
        {
            return NotFound(new { error = "Conversación no encontrada" });
        }

        return Ok(new
        {
            id = conversation.Id.Value,
            phoneNumber = conversation.PhoneNumber,
            state = conversation.State.ToString(),
            studentId = conversation.StudentId?.Value,
            currentEvaluationSessionId = conversation.CurrentEvaluationSessionId?.Value,
            questionIndex = conversation.QuestionIndex,
            totalQuestions = conversation.TotalQuestions,
            lastMessageAt = conversation.LastMessageAt,
            metaWindowExpiresAt = conversation.MetaWindowExpiresAt,
            evaluationExpiresAt = conversation.EvaluationExpiresAt,
            createdAt = conversation.CreatedAt
        });
    }

    /// <summary>
    /// Gets message history for a student
    /// </summary>
    [HttpGet("messages/{studentId:guid}")]
    public async Task<IActionResult> GetMessages(Guid studentId, [FromQuery] int limit = 50)
    {
        var messages = await _messageRepository.GetByStudentIdAsync(new StudentId(studentId), limit);

        return Ok(messages.Select(m => new
        {
            id = m.Id.Value,
            metaMessageId = m.MetaMessageId,
            phoneNumber = m.PhoneNumber,
            direction = m.Direction.ToString(),
            type = m.Type.ToString(),
            content = m.Content,
            status = m.Status.ToString(),
            errorCode = m.ErrorCode,
            errorMessage = m.ErrorMessage,
            createdAt = m.CreatedAt,
            sentAt = m.SentAt,
            deliveredAt = m.DeliveredAt,
            readAt = m.ReadAt
        }));
    }

    /// <summary>
    /// Gets pending messages that need retry
    /// </summary>
    [HttpGet("messages/pending")]
    public async Task<IActionResult> GetPendingMessages([FromQuery] int maxRetries = 3)
    {
        var messages = await _messageRepository.GetPendingRetriesAsync(maxRetries);

        return Ok(new
        {
            count = messages.Count,
            messages = messages.Select(m => new
            {
                id = m.Id.Value,
                phoneNumber = m.PhoneNumber,
                status = m.Status.ToString(),
                retryCount = m.RetryCount,
                createdAt = m.CreatedAt
            })
        });
    }

    /// <summary>
    /// Gets expired conversations for cleanup
    /// </summary>
    [HttpGet("conversations/expired")]
    public async Task<IActionResult> GetExpiredConversations([FromQuery] int hoursInactive = 48)
    {
        var conversations = await _conversationRepository.GetExpiredConversationsAsync(
            TimeSpan.FromHours(hoursInactive));

        return Ok(new
        {
            count = conversations.Count,
            conversations = conversations.Select(c => new
            {
                id = c.Id.Value,
                phoneNumber = c.PhoneNumber,
                state = c.State.ToString(),
                lastMessageAt = c.LastMessageAt
            })
        });
    }

    /// <summary>
    /// Sends bulk reminders to students with pending evaluations
    /// </summary>
    [HttpPost("send-bulk-reminders")]
    public async Task<IActionResult> SendBulkReminders([FromBody] SendBulkRemindersRequest request)
    {
        var command = new Application.UseCase.WhatsApp.Commands.SendBulkReminders.SendBulkRemindersCommand(
            request.CutId,
            request.ShiftId,
            request.ModuleId);

        var result = await _sender.Send(command);

        return result.Match(
            response => Ok(new
            {
                success = true,
                totalStudents = response.TotalStudents,
                successCount = response.SuccessCount,
                failedCount = response.FailedCount,
                failedPhoneNumbers = response.FailedPhoneNumbers,
                message = $"Se enviaron {response.SuccessCount} recordatorios de {response.TotalStudents} estudiantes"
            }),
            errors => Problem(errors));
    }

    /// <summary>
    /// Notifies students that a cut has been closed
    /// </summary>
    [HttpPost("notify-cut-closed/{cutId:guid}")]
    public async Task<IActionResult> NotifyCutClosed(Guid cutId)
    {
        var command = new Application.UseCase.WhatsApp.Commands.NotifyCutClosed.NotifyCutClosedCommand(cutId);

        var result = await _sender.Send(command);

        return result.Match(
            response => Ok(new
            {
                success = true,
                cutId = response.CutId,
                cutName = response.CutName,
                totalStudents = response.TotalStudents,
                notificationsSent = response.NotificationsSent,
                notificationsFailed = response.NotificationsFailed,
                conversationsCompleted = response.ConversationsCompleted
            }),
            errors => Problem(errors));
    }

    /// <summary>
    /// Health check for WhatsApp configuration
    /// </summary>
    [HttpGet("health")]
    public IActionResult HealthCheck()
    {
        var isConfigured = _options.IsConfigured();

        return Ok(new
        {
            configured = isConfigured,
            phoneNumberId = !string.IsNullOrEmpty(_options.PhoneNumberId) ? _options.PhoneNumberId : "NOT SET",
            phoneNumberIdLength = _options.PhoneNumberId?.Length ?? 0,
            accessToken = !string.IsNullOrEmpty(_options.AccessToken) ? $"SET (length: {_options.AccessToken.Length})" : "NOT SET",
            webhookVerifyToken = !string.IsNullOrEmpty(_options.WebhookVerifyToken) ? "SET" : "NOT SET",
            apiVersion = _options.ApiVersion,
            baseUrl = _options.BaseUrl,
            messagesUrl = _options.GetMessagesUrl(),
            templates = new
            {
                evaluationReminder = _options.Templates.EvaluationReminder,
                cutClosed = _options.Templates.CutClosed
            }
        });
    }

    #region Private Methods

    /// <summary>
    /// Procesa el webhook usando servicios del scope proporcionado (para background processing)
    /// </summary>
    private async Task ProcessWebhookPayloadWithScopeAsync(
        WebhookPayload payload,
        IWhatsAppMessageRepository messageRepository,
        IWhatsAppConversationRepository conversationRepository,
        IStudentRepository studentRepository,
        IUnitOfWork unitOfWork,
        IWhatsAppService whatsAppService,
        IWhatsAppMessageHandler messageHandler,
        ILogger logger)
    {
        if (payload.Object != "whatsapp_business_account")
        {
            logger.LogWarning("Received non-WhatsApp payload: {Object}", payload.Object);
            return;
        }

        foreach (var entry in payload.Entry)
        {
            foreach (var change in entry.Changes)
            {
                if (change.Field != "messages")
                    continue;

                // Procesar mensajes entrantes
                if (change.Value.Messages != null)
                {
                    foreach (var message in change.Value.Messages)
                    {
                        await ProcessIncomingMessageWithScopeAsync(
                            message, 
                            change.Value.Contacts?.FirstOrDefault(),
                            messageRepository,
                            conversationRepository,
                            studentRepository,
                            unitOfWork,
                            whatsAppService,
                            messageHandler,
                            logger);
                    }
                }

                // Procesar actualizaciones de estado
                if (change.Value.Statuses != null)
                {
                    foreach (var status in change.Value.Statuses)
                    {
                        await ProcessStatusUpdateWithScopeAsync(
                            status,
                            messageRepository,
                            unitOfWork,
                            logger);
                    }
                }
            }
        }
    }

    private async Task ProcessIncomingMessageWithScopeAsync(
        WebhookMessage message, 
        WebhookContact? contact,
        IWhatsAppMessageRepository messageRepository,
        IWhatsAppConversationRepository conversationRepository,
        IStudentRepository studentRepository,
        IUnitOfWork unitOfWork,
        IWhatsAppService whatsAppService,
        IWhatsAppMessageHandler messageHandler,
        ILogger logger)
    {
        logger.LogInformation(
            "Incoming message from {From} - Type: {Type} - ID: {Id}",
            message.From, message.Type, message.Id);

        // Verificar idempotencia
        if (await messageRepository.ExistsByMetaMessageIdAsync(message.Id))
        {
            logger.LogWarning("Duplicate message received: {MessageId}", message.Id);
            return;
        }

        // Extraer contenido según tipo de mensaje
        var content = ExtractMessageContent(message);
        var messageType = ParseMessageType(message.Type);

        // Buscar estudiante por teléfono
        var student = await studentRepository.GetByPhoneNumber(message.From);

        // Crear registro del mensaje entrante
        var whatsappMessage = WhatsAppMessage.CreateInbound(
            message.Id,
            message.From,
            messageType,
            content,
            student?.Id);

        messageRepository.Add(whatsappMessage);

        // Obtener o crear conversación
        var conversation = await conversationRepository.GetOrCreateAsync(message.From, student?.Id);
        conversation.UpdateLastMessage();

        await unitOfWork.SaveChangesAsync();

        // Marcar como leído
        await whatsAppService.MarkMessageAsReadAsync(message.Id);

        // Procesar flujo de conversación
        await ProcessConversationFlowWithScopeAsync(
            conversation, 
            student, 
            content, 
            messageType,
            messageRepository,
            unitOfWork,
            whatsAppService,
            messageHandler,
            logger);
    }

    private async Task ProcessConversationFlowWithScopeAsync(
        WhatsAppConversation conversation,
        Student? student,
        string content,
        MessageType messageType,
        IWhatsAppMessageRepository messageRepository,
        IUnitOfWork unitOfWork,
        IWhatsAppService whatsAppService,
        IWhatsAppMessageHandler messageHandler,
        ILogger logger)
    {
        string responseMessage;

        if (student == null)
        {
            responseMessage = "No encontramos tu número registrado en el sistema. Por favor, contacta a tu institución para verificar tu registro.";
        }
        else
        {
            // Usar el handler para procesar el mensaje y obtener la respuesta
            var result = await messageHandler.HandleIncomingMessageAsync(
                conversation,
                student,
                content,
                messageType);

            if (result.IsError)
            {
                logger.LogError("Error processing message flow: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
                responseMessage = "Ocurrió un error al procesar tu mensaje. Por favor, intenta de nuevo.";
            }
            else
            {
                responseMessage = result.Value;
            }

            // Guardar cambios de la conversación (estado actualizado por el handler)
            await unitOfWork.SaveChangesAsync();
        }

        // Enviar la respuesta al usuario
        var sendResult = await whatsAppService.SendTextMessageAsync(conversation.PhoneNumber, responseMessage);

        if (sendResult.IsError)
        {
            logger.LogError("Error sending response: {Errors}",
                string.Join(", ", sendResult.Errors.Select(e => e.Description)));
        }
        else
        {
            // Registrar el mensaje de salida
            var outboundMessage = WhatsAppMessage.CreateOutbound(
                conversation.PhoneNumber,
                MessageType.Text,
                responseMessage,
                null, // templateName
                student?.Id,
                conversation.CurrentEvaluationSessionId);

            // Marcar como enviado con el ID de Meta
            outboundMessage.MarkAsSent(sendResult.Value);

            messageRepository.Add(outboundMessage);
            await unitOfWork.SaveChangesAsync();
        }
    }

    private async Task ProcessStatusUpdateWithScopeAsync(
        WebhookStatus status,
        IWhatsAppMessageRepository messageRepository,
        IUnitOfWork unitOfWork,
        ILogger logger)
    {
        logger.LogDebug(
            "Status update for message {MessageId}: {Status}",
            status.Id, status.Status);

        var message = await messageRepository.GetByMetaMessageIdAsync(status.Id);
        if (message == null)
        {
            logger.LogDebug("Status update for unknown message: {MessageId}", status.Id);
            return;
        }

        switch (status.Status.ToLowerInvariant())
        {
            case "sent":
                message.MarkAsSent(status.Id);
                break;
            case "delivered":
                message.MarkAsDelivered();
                break;
            case "read":
                message.MarkAsRead();
                break;
            case "failed":
                var errorCode = status.Errors?.FirstOrDefault()?.Code.ToString() ?? "UNKNOWN";
                var errorMessage = status.Errors?.FirstOrDefault()?.Title ?? "Error desconocido";
                message.MarkAsFailed(errorCode, errorMessage);
                logger.LogError(
                    "Message {MessageId} failed: {ErrorCode} - {ErrorMessage}",
                    status.Id, errorCode, errorMessage);
                break;
        }

        await unitOfWork.SaveChangesAsync();
    }

    // Métodos legacy (ya no se usan, pero se mantienen por compatibilidad)
    private async Task ProcessWebhookPayloadAsync(WebhookPayload payload) => 
        await Task.CompletedTask;

    private async Task ProcessStatusUpdateAsync(WebhookStatus status) => 
        await Task.CompletedTask;

    private static string ExtractMessageContent(WebhookMessage message)
    {
        return message.Type.ToLowerInvariant() switch
        {
            "text" => message.Text?.Body ?? string.Empty,
            "interactive" => message.Interactive?.ButtonReply?.Title 
                          ?? message.Interactive?.ListReply?.Title 
                          ?? string.Empty,
            "button" => message.Button?.Text ?? string.Empty,
            _ => string.Empty
        };
    }

    private static MessageType ParseMessageType(string type)
    {
        return type.ToLowerInvariant() switch
        {
            "text" => MessageType.Text,
            "template" => MessageType.Template,
            "interactive" => MessageType.Interactive,
            "button" => MessageType.Button,
            "image" => MessageType.Image,
            "document" => MessageType.Document,
            _ => MessageType.Unknown
        };
    }

    #endregion
}

#region Request DTOs

public record SendTestMessageRequest(string PhoneNumber, string Message);

public record SendReminderRequest(string? ProfessorName, string? ModuleName, string? SubjectName);

public record SendBulkRemindersRequest(Guid? CutId, Guid? ShiftId, Guid? ModuleId);

#endregion
