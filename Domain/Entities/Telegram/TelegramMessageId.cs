namespace Domain.Entities.Telegram;

public sealed record TelegramMessageId(Guid Value) : StronglyTypedId(Value)
{
    public static TelegramMessageId New() => new(Guid.NewGuid());
}
