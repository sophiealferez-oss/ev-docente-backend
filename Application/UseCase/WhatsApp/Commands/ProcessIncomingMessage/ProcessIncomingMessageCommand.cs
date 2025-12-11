using Application.Abstractions.Messaging;

namespace Application.UseCase.WhatsApp.Commands.ProcessIncomingMessage;

/// <summary>
/// Command para procesar un mensaje entrante de WhatsApp
/// </summary>
public sealed record ProcessIncomingMessageCommand(
    string PhoneNumber,
    string MetaMessageId,
    string MessageType,
    string Content,
    string? ContactName = null
) : ICommand<ProcessIncomingMessageResponse>;

/// <summary>
/// Respuesta del procesamiento del mensaje
/// </summary>
public sealed record ProcessIncomingMessageResponse(
    bool Success,
    string? ResponseMessage,
    string? ConversationState,
    int? QuestionIndex,
    int? TotalQuestions
);
