namespace BuildingBlocks.Shared.Abstractions;

public interface IAuditable
{
    DateTime CreatedAt { get; }
    DateTime? UpdatedAt { get; }
}
