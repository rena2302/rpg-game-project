using BuildingBlocks.Shared.Abstractions;

namespace BuildingBlocks.Shared.Core;

public abstract class AuditableAggregateRoot : AggregateRoot, IAuditable
{
    public DateTime CreatedAt { get; protected set; }
    public DateTime? UpdatedAt { get; protected set; } 
}