using BuildingBlocks.Shared.ValueObjects.Base;

namespace BuildingBlocks.Shared.ValueObjects.Combat;

public sealed class Damage : ValueObject
{
    public int Value { get; }

    public Damage(int value)
    {
        Value = Math.Max(0, value); 
    }

    public Damage Multiply(double multiplier)
    {
        int newValue = (int)(Value * multiplier);
        return new Damage(newValue);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}