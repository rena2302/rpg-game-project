using BuildingBlocks.Shared.Abstractions;

namespace BuildingBlocks.Shared.Core;

public abstract class Entity : IEntity
{
    public Guid Id { get; protected set; }

    protected Entity()
    {
        Id = Guid.NewGuid();
    }
}