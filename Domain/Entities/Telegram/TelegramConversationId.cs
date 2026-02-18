namespace Domain.Entities.Telegram;

public sealed record TelegramConversationId(Guid Value) : StronglyTypedId(Value)
{
    public static TelegramConversationId New() => new(Guid.NewGuid());
}
