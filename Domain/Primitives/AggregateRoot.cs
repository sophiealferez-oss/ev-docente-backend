namespace Domain.Primitives;

public interface IHasDomainEvents
{
    IReadOnlyList<DomainEvent> GetDomainEvents();
    void ClearDomainEvents();
}

public abstract class AggregateRoot<TId> : IHasDomainEvents
{
    private readonly List<DomainEvent> _domainEvents = new();

    protected AggregateRoot(TId id)
    {
        Id = id;
    }

    // Constructor protegido sin parámetros para EF Core
    protected AggregateRoot() { Id = default!; }

    public IReadOnlyList<DomainEvent> GetDomainEvents() => _domainEvents.AsReadOnly();
    protected void AddDomainEvent(DomainEvent domainEvent) => _domainEvents.Add(domainEvent);
    public void ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>
    /// Identificador único de la entidad. El setter es protected para permitir
    /// que EF Core hidrate la entidad, pero previene modificaciones externas.
    /// </summary>
    public TId Id { get; protected set; }
}
