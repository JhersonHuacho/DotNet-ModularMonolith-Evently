namespace Evently.Modules.Events.Domain.Abstractions;

public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent()
    {
        Id = Guid.NewGuid();
        OcurredOnUtc = DateTime.UtcNow;
    }

    protected DomainEvent(Guid id, DateTime ocurredOnUtc)
    {
        Id = id;
        OcurredOnUtc = ocurredOnUtc;
    }

    public Guid Id { get; init; }

    public DateTime OcurredOnUtc { get; init; }
}
