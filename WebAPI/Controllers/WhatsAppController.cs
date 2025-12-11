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

    public WhatsAppController(
        ISender sender,
        IWhatsAppService whatsAppService,
        IWhatsAppMessageHandler messageHandler,
        IWhatsAppMessageRepository messageRepository,
        IWhatsAppConversationRepository conversationRepository,
        IStudentRepository studentRepository,
        IUnitOfWork unitOfWork,
        IOptions<WhatsAppOptions> options,
        ILogger<WhatsAppController> logger)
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
        // Meta espera una respuesta 200 rápida, procesar async después
        _ = Task.Run(async () =>
        {
            try
            {
                await ProcessWebhookPayloadAsync(payload);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing webhook payload");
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
    /// Template: ¡Hola {1}! Estamos haciendo cambios reales en la Universidad...
    /// {1} = Nombre estudiante, {2} = Nombre profesor, {3} = Nombre módulo, {4} = Nombre materia
    /// </summary>
    [HttpPost("send-reminder/{studentId:guid}")]
    public async Task<IActionResult> SendReminder(Guid studentId, [FromBody] SendReminderRequest? request = null)
    {
        var student = await _studentRepository.GetById(new StudentId(studentId));
        if (student == null)
        {
            return NotFound(new { error = "Estudiante no encontrado" });
        }

        var parameters = new Dictionary<string, string>
        {
            { "1", student.FullName ?? "Estudiante" },
            { "2", request?.ProfessorName ?? "tu docente" },
            { "3", request?.ModuleName ?? "el módulo" },
            { "4", request?.SubjectName ?? "la materia" }
        };

        var result = await _whatsAppService.SendTemplateMessageAsync(
            student.PhoneNumber,
            _options.Templates.EvaluationReminder,
            parameters);

        return result.Match(
            messageId => Ok(new { success = true, messageId, phoneNumber = student.PhoneNumber }),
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

    private async Task ProcessWebhookPayloadAsync(WebhookPayload payload)
    {
        if (payload.Object != "whatsapp_business_account")
        {
            _logger.LogWarning("Received non-WhatsApp payload: {Object}", payload.Object);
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
                        await ProcessIncomingMessageAsync(message, change.Value.Contacts?.FirstOrDefault());
                    }
                }

                // Procesar actualizaciones de estado
                if (change.Value.Statuses != null)
                {
                    foreach (var status in change.Value.Statuses)
                    {
                        await ProcessStatusUpdateAsync(status);
                    }
                }
            }
        }
    }

    private async Task ProcessIncomingMessageAsync(WebhookMessage message, WebhookContact? contact)
    {
        _logger.LogInformation(
            "Incoming message from {From} - Type: {Type} - ID: {Id}",
            message.From, message.Type, message.Id);

        // Verificar idempotencia
        if (await _messageRepository.ExistsByMetaMessageIdAsync(message.Id))
        {
            _logger.LogWarning("Duplicate message received: {MessageId}", message.Id);
            return;
        }

        // Extraer contenido según tipo de mensaje
        var content = ExtractMessageContent(message);
        var messageType = ParseMessageType(message.Type);

        // Buscar estudiante por teléfono
        var student = await _studentRepository.GetByPhoneNumber(message.From);

        // Crear registro del mensaje entrante
        var whatsappMessage = WhatsAppMessage.CreateInbound(
            message.Id,
            message.From,
            messageType,
            content,
            student?.Id);

        _messageRepository.Add(whatsappMessage);

        // Obtener o crear conversación
        var conversation = await _conversationRepository.GetOrCreateAsync(message.From, student?.Id);
        conversation.UpdateLastMessage();

        await _unitOfWork.SaveChangesAsync();

        // Marcar como leído
        await _whatsAppService.MarkMessageAsReadAsync(message.Id);

        // Procesar flujo de conversación
        await ProcessConversationFlowAsync(conversation, student, content, messageType);
    }

    private async Task ProcessConversationFlowAsync(
        WhatsAppConversation conversation,
        Student? student,
        string content,
        MessageType messageType)
    {
        string responseMessage;

        if (student == null)
        {
            responseMessage = "No encontramos tu número registrado en el sistema. Por favor, contacta a tu institución para verificar tu registro.";
        }
        else
        {
            // Usar el handler para procesar el mensaje y obtener la respuesta
            var result = await _messageHandler.HandleIncomingMessageAsync(
                conversation,
                student,
                content,
                messageType);

            if (result.IsError)
            {
                _logger.LogError("Error processing message flow: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
                responseMessage = "Ocurrió un error al procesar tu mensaje. Por favor, intenta de nuevo.";
            }
            else
            {
                responseMessage = result.Value;
            }

            // Guardar cambios de la conversación (estado actualizado por el handler)
            await _unitOfWork.SaveChangesAsync();
        }

        // Enviar la respuesta al usuario
        var sendResult = await _whatsAppService.SendTextMessageAsync(conversation.PhoneNumber, responseMessage);

        if (sendResult.IsError)
        {
            _logger.LogError("Error sending response: {Errors}",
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

            _messageRepository.Add(outboundMessage);
            await _unitOfWork.SaveChangesAsync();
        }
    }

    private async Task ProcessStatusUpdateAsync(WebhookStatus status)
    {
        _logger.LogDebug(
            "Status update for message {MessageId}: {Status}",
            status.Id, status.Status);

        var message = await _messageRepository.GetByMetaMessageIdAsync(status.Id);
        if (message == null)
        {
            _logger.LogWarning("Status update for unknown message: {MessageId}", status.Id);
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
                _logger.LogError(
                    "Message {MessageId} failed: {ErrorCode} - {ErrorMessage}",
                    status.Id, errorCode, errorMessage);
                break;
        }

        await _unitOfWork.SaveChangesAsync();
    }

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
