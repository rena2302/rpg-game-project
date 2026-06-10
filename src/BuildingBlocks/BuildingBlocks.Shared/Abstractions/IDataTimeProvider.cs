namespace BuildingBlocks.Shared.Abstractions;

public interface IDataTimeProvider
{
    DateTime UtcNow { get; }
}