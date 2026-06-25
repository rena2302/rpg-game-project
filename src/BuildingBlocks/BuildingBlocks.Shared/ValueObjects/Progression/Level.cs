using BuildingBlocks.Shared.ValueObjects.Base;

namespace BuildingBlocks.Shared.ValueObjects.Progression;

public sealed class Level : ValueObject
{
    public int Value { get; }

    public Level(int value)
    {
        if (value < 1)
        {
            value = 1;
        }

        Value = value;
    }

    public Level Increase()
    {
        return new Level(Value + 1);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}