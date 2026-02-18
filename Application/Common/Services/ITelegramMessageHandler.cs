using Domain.Entities.Students;
using Domain.Entities.Telegram;
using Domain.Entities.WhatsApp;

namespace Application.Common.Services;

public interface ITelegramMessageHandler
{
    Task<ErrorOr<string>> HandleIncomingMessageAsync(
        TelegramConversation conversation,
        Student student,
        string messageContent,
        MessageType messageType,
        CancellationToken cancellationToken = default);
}
