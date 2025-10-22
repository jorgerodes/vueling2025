namespace GNB.Domain.Abstractions;

public abstract class Entity<TEntityId> : IEntity
{
   
    public TEntityId Id { get; protected set; } = default!;

    protected Entity() { }

    protected Entity(TEntityId id)
    {
        Id = id;
    }

    private readonly List<IDomainEvent> _domainEvents = new();

    public void ClearDomainEvents() => _domainEvents.Clear();

    protected void RaiseDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    public IReadOnlyList<IDomainEvent> GetDomainEvents() => _domainEvents.ToList();
}



