using BuildingBlocks.Shared.ValueObjects.Base;

namespace BuildingBlocks.Shared.ValueObjects.Combat;

public sealed class CriticalChance : ValueObject
{
    public double Percentage { get; }

    public CriticalChance(double value)
    {
        Percentage = Math.Clamp(value, 0, 100);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Percentage;
    }
}