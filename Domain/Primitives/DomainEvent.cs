namespace Domain.Primitives;

public abstract record DomainEvent : INotification
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
    public Guid CorrelationId {get; init;}
    public string Origin { get; init; }
    public string CreatedBy { get; init; }

    protected DomainEvent(
        Guid? correlationId = null,
        string origin = "",
        string createdBy = "")
    {
        CorrelationId = correlationId ?? Guid.NewGuid();
        Origin = origin;
        CreatedBy = createdBy;
    }
}