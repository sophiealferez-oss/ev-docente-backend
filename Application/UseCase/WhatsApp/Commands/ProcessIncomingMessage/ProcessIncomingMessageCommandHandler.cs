using Application.Abstractions.Messaging;
using Application.Common.Services;
using Domain.Abstractions;
using Domain.DomainErrors;
using Domain.Entities.WhatsApp;
using Microsoft.Extensions.Logging;

namespace Application.UseCase.WhatsApp.Commands.ProcessIncomingMessage;

/// <summary>
/// Handler para procesar mensajes entrantes de WhatsApp
/// </summary>
public sealed class ProcessIncomingMessageCommandHandler 
    : ICommandHandler<ProcessIncomingMessageCommand, ProcessIncomingMessageResponse>
{
    private readonly IWhatsAppMessageRepository _messageRepository;
    private readonly IWhatsAppConversationRepository _conversationRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IWhatsAppMessageHandler _messageHandler;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProcessIncomingMessageCommandHandler> _logger;

    public ProcessIncomingMessageCommandHandler(
        IWhatsAppMessageRepository messageRepository,
        IWhatsAppConversationRepository conversationRepository,
        IStudentRepository studentRepository,
        IWhatsAppMessageHandler messageHandler,
        IUnitOfWork unitOfWork,
        ILogger<ProcessIncomingMessageCommandHandler> logger)
    {
        _messageRepository = messageRepository;
        _conversationRepository = conversationRepository;
        _studentRepository = studentRepository;
        _messageHandler = messageHandler;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ErrorOr<ProcessIncomingMessageResponse>> Handle(
        ProcessIncomingMessageCommand request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing incoming message from {PhoneNumber} - Type: {Type} - MetaId: {MetaId}",
            request.PhoneNumber, request.MessageType, request.MetaMessageId);

        // 1. Verificar idempotencia (evitar procesar mensajes duplicados)
        if (await _messageRepository.ExistsByMetaMessageIdAsync(request.MetaMessageId, cancellationToken))
        {
            _logger.LogWarning("Duplicate message received: {MetaMessageId}", request.MetaMessageId);
            return new ProcessIncomingMessageResponse(
                Success: false,
                ResponseMessage: null,
                ConversationState: null,
                QuestionIndex: null,
                TotalQuestions: null);
        }

        // 2. Buscar estudiante por número de teléfono
        var student = await _studentRepository.GetByPhoneNumber(request.PhoneNumber);

        // 3. Crear registro del mensaje entrante
        var messageType = ParseMessageType(request.MessageType);
        var inboundMessage = WhatsAppMessage.CreateInbound(
            request.MetaMessageId,
            request.PhoneNumber,
            messageType,
            request.Content,
            student?.Id);

        _messageRepository.Add(inboundMessage);

        // 4. Obtener o crear conversación
        var conversation = await _conversationRepository.GetOrCreateAsync(
            request.PhoneNumber,
            student?.Id,
            cancellationToken);

        conversation.UpdateLastMessage();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 5. Si no hay estudiante asociado, responder con mensaje de error
        if (student == null)
        {
            _logger.LogWarning("No student found for phone number: {PhoneNumber}", request.PhoneNumber);
            
            return new ProcessIncomingMessageResponse(
                Success: true,
                ResponseMessage: "No encontramos tu número registrado en el sistema. Por favor, contacta a tu institución para verificar tus datos.",
                ConversationState: conversation.State.ToString(),
                QuestionIndex: null,
                TotalQuestions: null);
        }

        // 6. Procesar el mensaje con el handler de flujo de conversación
        var handlerResult = await _messageHandler.HandleIncomingMessageAsync(
            conversation,
            student,
            request.Content,
            messageType,
            cancellationToken);

        if (handlerResult.IsError)
        {
            _logger.LogError(
                "Error processing message for {PhoneNumber}: {Errors}",
                request.PhoneNumber,
                string.Join(", ", handlerResult.Errors.Select(e => e.Description)));

            return new ProcessIncomingMessageResponse(
                Success: false,
                ResponseMessage: "Ocurrió un error al procesar tu mensaje. Por favor, intenta de nuevo.",
                ConversationState: conversation.State.ToString(),
                QuestionIndex: conversation.QuestionIndex,
                TotalQuestions: conversation.TotalQuestions);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ProcessIncomingMessageResponse(
            Success: true,
            ResponseMessage: handlerResult.Value,
            ConversationState: conversation.State.ToString(),
            QuestionIndex: conversation.QuestionIndex,
            TotalQuestions: conversation.TotalQuestions);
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
}
