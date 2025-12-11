namespace Domain.Entities.WhatsApp;

public sealed record WhatsAppMessageId(Guid Value) : StronglyTypedId(Value)
{
    public static WhatsAppMessageId New() => new(Guid.NewGuid());
}
