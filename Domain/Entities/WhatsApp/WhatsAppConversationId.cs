namespace Domain.Entities.WhatsApp;

public sealed record WhatsAppConversationId(Guid Value) : StronglyTypedId(Value)
{
    public static WhatsAppConversationId New() => new(Guid.NewGuid());
}
