using BuildingBlocks.Shared.ValueObjects.Base;

namespace BuildingBlocks.Shared.ValueObjects.World;

public sealed class Position : ValueObject
{
    public int X { get; }
    public int Y { get; }

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return X;
        yield return Y;
    }
}