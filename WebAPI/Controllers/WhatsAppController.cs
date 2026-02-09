using Application.Common.Services;
using Application.UseCase.Students.Commands.Create;
using Application.UseCase.StudentEnrollments.Commands.Create;
using Domain.Abstractions;
using Domain.Entities.Students;
using Domain.Entities.WhatsApp;
using Infrastructure.Services.WhatsApp;
using Infrastructure.Services.WhatsApp.DTOs;
using Microsoft.EntityFrameworkCore;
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

        // Verificar si estamos en un estado de registro (no requiere Student)
        var isRegistrationState = conversation.State is
            ConversationState.AwaitingRegistrationName or
            ConversationState.AwaitingRegistrationDocument or
            ConversationState.AwaitingRegistrationSubject or
            ConversationState.AwaitingRegistrationConfirmation;

        if (student == null && !isRegistrationState)
        {
            // Estudiante no registrado → iniciar auto-registro
            conversation.StartRegistration();
            await unitOfWork.SaveChangesAsync();

            responseMessage = "👋 ¡Hola! No encontramos tu número en nuestro sistema.\n\n" +
                "Vamos a registrarte rápidamente para que puedas evaluar a tus docentes.\n\n" +
                "📝 *Paso 1 de 4:* ¿Cuál es tu nombre completo?";
        }
        else if (student == null && isRegistrationState)
        {
            // Continuar flujo de auto-registro
            responseMessage = await HandleRegistrationFlowAsync(
                conversation, content, unitOfWork, logger);
        }
        else
        {
            // Estudiante registrado → flujo normal de evaluación
            var result = await messageHandler.HandleIncomingMessageAsync(
                conversation,
                student!,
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
                student?.Id ?? conversation.StudentId,
                conversation.CurrentEvaluationSessionId);

            // Marcar como enviado con el ID de Meta
            outboundMessage.MarkAsSent(sendResult.Value);

            messageRepository.Add(outboundMessage);
            await unitOfWork.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Maneja el flujo de auto-registro paso a paso
    /// </summary>
    private async Task<string> HandleRegistrationFlowAsync(
        WhatsAppConversation conversation,
        string content,
        IUnitOfWork unitOfWork,
        ILogger logger)
    {
        var trimmed = content.Trim();

        // Comando CANCELAR durante registro
        if (trimmed.Equals("CANCELAR", StringComparison.OrdinalIgnoreCase) ||
            trimmed.Equals("cancelar", StringComparison.OrdinalIgnoreCase))
        {
            conversation.CancelRegistration();
            await unitOfWork.SaveChangesAsync();
            return "Registro cancelado. Cuando quieras registrarte, envía cualquier mensaje.";
        }

        return conversation.State switch
        {
            ConversationState.AwaitingRegistrationName =>
                await HandleRegistrationNameAsync(conversation, trimmed, unitOfWork, logger),
            ConversationState.AwaitingRegistrationDocument =>
                await HandleRegistrationDocumentAsync(conversation, trimmed, unitOfWork, logger),
            ConversationState.AwaitingRegistrationSubject =>
                await HandleRegistrationSubjectAsync(conversation, trimmed, unitOfWork, logger),
            ConversationState.AwaitingRegistrationConfirmation =>
                await HandleRegistrationConfirmationAsync(conversation, trimmed, unitOfWork, logger),
            _ => "Ocurrió un error en el registro. Envía cualquier mensaje para reiniciar."
        };
    }

    private async Task<string> HandleRegistrationNameAsync(
        WhatsAppConversation conversation,
        string content,
        IUnitOfWork unitOfWork,
        ILogger logger)
    {
        if (content.Length < 3)
        {
            return "El nombre es muy corto. Por favor, escribe tu nombre completo (nombre y apellido).";
        }

        if (content.Length > 100)
        {
            return "El nombre es muy largo. Por favor, escribe tu nombre completo (máximo 100 caracteres).";
        }

        conversation.SetRegistrationName(content);
        await unitOfWork.SaveChangesAsync();

        logger.LogInformation("Registro - Nombre recibido: {Name} para {Phone}",
            content, conversation.PhoneNumber);

        return $"✅ Nombre: *{content}*\n\n" +
            "📝 *Paso 2 de 4:* ¿Cuál es tu número de documento de identidad?";
    }

    private async Task<string> HandleRegistrationDocumentAsync(
        WhatsAppConversation conversation,
        string content,
        IUnitOfWork unitOfWork,
        ILogger logger)
    {
        // Limpiar el documento (solo números y letras)
        var cleanDoc = new string(content.Where(c => char.IsLetterOrDigit(c)).ToArray());

        if (cleanDoc.Length < 5)
        {
            return "El documento es muy corto. Por favor, escribe tu número de documento correctamente.";
        }

        if (cleanDoc.Length > 20)
        {
            return "El documento es muy largo. Por favor, verifica tu número de documento.";
        }

        conversation.SetRegistrationDocument(cleanDoc);
        await unitOfWork.SaveChangesAsync();

        logger.LogInformation("Registro - Documento recibido: {Doc} para {Phone}",
            cleanDoc, conversation.PhoneNumber);

        return $"✅ Documento: *{cleanDoc}*\n\n" +
            "📝 *Paso 3 de 4:* ¿Cuál es el nombre de la materia que deseas evaluar?\n\n" +
            "_Escribe el nombre tal como lo conoces, por ejemplo: \"Cálculo\" o \"Programación\"._";
    }

    private async Task<string> HandleRegistrationSubjectAsync(
        WhatsAppConversation conversation,
        string content,
        IUnitOfWork unitOfWork,
        ILogger logger)
    {
        if (content.Length < 2)
        {
            return "Por favor, escribe el nombre de la materia que deseas evaluar.";
        }

        try
        {
            // Obtener todas las ModuleSubjects activas con sus datos relacionados
            using var scope = _serviceScopeFactory.CreateScope();
            var moduleSubjectRepo = scope.ServiceProvider.GetRequiredService<IModuleSubjectRepository>();
            var openAiService = scope.ServiceProvider.GetRequiredService<IOpenAIService>();

            // Cargar todas las ModuleSubjects con Subject, Module, Period, Program
            var allModuleSubjects = await moduleSubjectRepo.GetAll()
                .Where(ms => !ms.IsDeleted)
                .Include(ms => ms.Subject)
                .Include(ms => ms.Module)
                    .ThenInclude(m => m.Period)
                        .ThenInclude(p => p.Program)
                .ToListAsync();

            if (!allModuleSubjects.Any())
            {
                conversation.CancelRegistration();
                await unitOfWork.SaveChangesAsync();
                return "No hay materias disponibles en el sistema en este momento. Por favor, contacta a tu institución.";
            }

            // Crear lista de nombres únicos de materias con programa para el match
            var subjectOptions = allModuleSubjects
                .Where(ms => ms.Subject != null && ms.Module?.Period?.Program != null)
                .Select(ms => $"{ms.Subject.Name} - {ms.Module.Period.Program.Name}")
                .Distinct()
                .ToList();

            if (!subjectOptions.Any())
            {
                conversation.CancelRegistration();
                await unitOfWork.SaveChangesAsync();
                return "No hay materias configuradas en el sistema. Por favor, contacta a tu institución.";
            }

            // Usar IA para match semántico
            var matchResult = await openAiService.MatchSubjectByName(content, subjectOptions);

            if (matchResult.IsError)
            {
                logger.LogError("Error en match semántico: {Errors}",
                    string.Join(", ", matchResult.Errors.Select(e => e.Description)));
                return "Ocurrió un error buscando la materia. Por favor, intenta de nuevo escribiendo el nombre de la materia.";
            }

            var matchedOption = matchResult.Value;

            if (matchedOption == null)
            {
                // No se encontró match
                var availableNames = allModuleSubjects
                    .Where(ms => ms.Subject != null)
                    .Select(ms => ms.Subject.Name)
                    .Distinct()
                    .Take(10)
                    .ToList();

                return "No encontramos una materia que coincida con lo que escribiste.\n\n" +
                    "*Materias disponibles:*\n" +
                    string.Join("\n", availableNames.Select(n => $"• {n}")) +
                    "\n\n_Intenta escribir el nombre exacto de tu materia._";
            }

            // Encontrar el ModuleSubject correspondiente al match
            var matched = allModuleSubjects.FirstOrDefault(ms =>
                ms.Subject != null && ms.Module?.Period?.Program != null &&
                $"{ms.Subject.Name} - {ms.Module.Period.Program.Name}" == matchedOption);

            if (matched == null)
            {
                return "Ocurrió un error identificando la materia. Por favor, intenta de nuevo.";
            }

            var subjectName = matched.Subject.Name ?? "Sin nombre";
            var programName = matched.Module.Period.Program.Name ?? "Sin programa";

            conversation.SetRegistrationSubjectMatch(matched.Id.Value, subjectName, programName);
            await unitOfWork.SaveChangesAsync();

            logger.LogInformation(
                "Registro - Match semántico: '{Input}' → '{Subject}' ({Program}) para {Phone}",
                content, subjectName, programName, conversation.PhoneNumber);

            return $"✅ Materia encontrada:\n\n" +
                $"📚 *{subjectName}*\n" +
                $"🏫 Programa: *{programName}*\n\n" +
                "📝 *Paso 4 de 4:* ¿Es correcta esta información?\n\n" +
                $"• Nombre: *{conversation.RegistrationFullName}*\n" +
                $"• Documento: *{conversation.RegistrationDocument}*\n" +
                $"• Materia: *{subjectName}*\n" +
                $"• Programa: *{programName}*\n\n" +
                "Responde *SI* para confirmar o *NO* para cancelar.";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error en HandleRegistrationSubjectAsync para {Phone}", conversation.PhoneNumber);
            return "Ocurrió un error buscando la materia. Por favor, intenta de nuevo.";
        }
    }

    private async Task<string> HandleRegistrationConfirmationAsync(
        WhatsAppConversation conversation,
        string content,
        IUnitOfWork unitOfWork,
        ILogger logger)
    {
        var normalized = content.ToUpperInvariant().Trim();

        if (normalized is "NO" or "N" or "CANCELAR")
        {
            conversation.CancelRegistration();
            await unitOfWork.SaveChangesAsync();
            return "Registro cancelado. Cuando quieras registrarte, envía cualquier mensaje.";
        }

        if (normalized is not ("SI" or "SÍ" or "S" or "YES" or "CONFIRMAR" or "OK"))
        {
            return "Por favor responde *SI* para confirmar o *NO* para cancelar el registro.";
        }

        try
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<ISender>();
            var studentRepo = scope.ServiceProvider.GetRequiredService<IStudentRepository>();
            var scopedUnitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var moduleSubjectRepo = scope.ServiceProvider.GetRequiredService<IModuleSubjectRepository>();

            // Verificar que no existe ya un estudiante con ese documento
            var existingStudent = await studentRepo.GetByDocumentAsync(conversation.RegistrationDocument!);
            if (existingStudent != null)
            {
                // El estudiante ya existe con ese documento, asociarlo
                conversation.CompleteRegistration(existingStudent.Id);
                await unitOfWork.SaveChangesAsync();

                logger.LogInformation(
                    "Registro - Estudiante existente asociado: {StudentId} para {Phone}",
                    existingStudent.Id.Value, conversation.PhoneNumber);

                return $"✅ ¡Encontramos tu cuenta existente, {existingStudent.FullName ?? conversation.RegistrationFullName}!\n\n" +
                    "Tu número de teléfono ha sido vinculado. Ahora puedes evaluar a tus docentes.\n\n" +
                    "Escribe *INICIAR* o cualquier mensaje para comenzar.";
            }

            // Crear nuevo estudiante via MediatR
            var createStudentResult = await mediator.Send(new CreateStudentCommand(
                conversation.RegistrationDocument!,
                conversation.PhoneNumber,
                conversation.RegistrationFullName));

            if (createStudentResult.IsError)
            {
                logger.LogError("Error creando estudiante: {Errors}",
                    string.Join(", ", createStudentResult.Errors.Select(e => e.Description)));
                return "Ocurrió un error al crear tu registro. Por favor, intenta de nuevo respondiendo *SI*.";
            }

            var newStudentId = new StudentId(createStudentResult.Value);

            // Crear la inscripción (StudentEnrollment) si tenemos ModuleSubject
            if (conversation.RegistrationModuleSubjectId.HasValue)
            {
                var moduleSubject = await moduleSubjectRepo.GetByIdAsync(
                    new Domain.Entities.ModuleSubjects.ModuleSubjectId(conversation.RegistrationModuleSubjectId.Value));

                if (moduleSubject != null)
                {
                    // Necesitamos ProgramId, PeriodId, ModuleId del ModuleSubject
                    // Cargar con relaciones
                    var msWithRelations = await moduleSubjectRepo.GetAll()
                        .Where(ms => ms.Id == moduleSubject.Id)
                        .Include(ms => ms.Module)
                            .ThenInclude(m => m.Period)
                        .FirstOrDefaultAsync();

                    if (msWithRelations?.Module?.Period != null)
                    {
                        // Buscar o crear un StudentShift para el estudiante
                        var studentShiftRepo = scope.ServiceProvider.GetRequiredService<IStudentShiftRepository>();
                        var shifts = await studentShiftRepo.GetByStudentId(newStudentId);
                        var studentShift = shifts.FirstOrDefault();

                        if (studentShift != null)
                        {
                            var createEnrollmentResult = await mediator.Send(
                                new CreateStudentEnrollmentCommand(
                                    newStudentId.Value,
                                    msWithRelations.Module.Period.ProgramId.Value,
                                    msWithRelations.Module.PeriodId.Value,
                                    msWithRelations.ModuleId.Value,
                                    studentShift.Id.Value,
                                    msWithRelations.Id.Value));

                            if (createEnrollmentResult.IsError)
                            {
                                logger.LogWarning(
                                    "No se pudo crear inscripción automática para {StudentId}: {Errors}",
                                    newStudentId.Value,
                                    string.Join(", ", createEnrollmentResult.Errors.Select(e => e.Description)));
                            }
                            else
                            {
                                logger.LogInformation(
                                    "Inscripción automática creada para estudiante {StudentId} en ModuleSubject {ModuleSubjectId}",
                                    newStudentId.Value, conversation.RegistrationModuleSubjectId.Value);
                            }
                        }
                        else
                        {
                            logger.LogWarning(
                                "No se encontró turno (StudentShift) para el nuevo estudiante {StudentId}. La inscripción se creará manualmente.",
                                newStudentId.Value);
                        }
                    }
                }
            }

            // Completar el registro
            conversation.CompleteRegistration(newStudentId);
            await unitOfWork.SaveChangesAsync();

            logger.LogInformation(
                "Registro completado: Estudiante {StudentId} ({Name}) registrado con teléfono {Phone}",
                newStudentId.Value, conversation.RegistrationFullName, conversation.PhoneNumber);

            return $"🎉 *¡Registro exitoso!*\n\n" +
                $"Bienvenido/a *{conversation.RegistrationFullName}*.\n" +
                "Tu cuenta ha sido creada en el sistema de evaluación docente de la *Universitaria de Colombia*.\n\n" +
                "Escribe *INICIAR* o cualquier mensaje para comenzar tu evaluación.";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error completando registro para {Phone}", conversation.PhoneNumber);
            return "Ocurrió un error al completar tu registro. Por favor, intenta de nuevo respondiendo *SI*.";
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
        var raw = message.Type.ToLowerInvariant() switch
        {
            "text" => message.Text?.Body ?? string.Empty,
            "interactive" => message.Interactive?.ButtonReply?.Title
                          ?? message.Interactive?.ListReply?.Title
                          ?? string.Empty,
            "button" => message.Button?.Text ?? string.Empty,
            _ => string.Empty
        };

        return SanitizeInput(raw);
    }

    /// <summary>
    /// Sanitiza input de usuario: remueve caracteres de control, limita longitud.
    /// </summary>
    private static string SanitizeInput(string input, int maxLength = 2000)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        // Remover caracteres de control excepto newline y tab
        var sanitized = new string(input
            .Where(c => !char.IsControl(c) || c == '\n' || c == '\t')
            .ToArray());

        // Limitar longitud
        if (sanitized.Length > maxLength)
            sanitized = sanitized[..maxLength];

        return sanitized.Trim();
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
