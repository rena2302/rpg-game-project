using BuildingBlocks.Shared.Abstractions;

namespace BuildingBlocks.Shared.DomainEvents;

public abstract class DomainEvent : IDomainEvent
{
    public DateTime OccurredOn { get; protected set; } = DateTime.UtcNow;
}