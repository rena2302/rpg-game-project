using BuildingBlocks.Shared.ValueObjects.Base;

namespace BuildingBlocks.Shared.ValueObjects.Progression;

public sealed class Experience : ValueObject
{
    public int Current { get; }
    public int Maximum { get; }

    public Experience(int current, int maximum)
    {
        Current = current;
        Maximum = maximum;
    }

    public Experience Gain(int amount)
    {
        if (amount < 0)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Experience gain amount cannot be negative.");
        }

        int newCurrent = Math.Min(Current + amount, Maximum);
        return new Experience(newCurrent, Maximum);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Current;
        yield return Maximum;
    }
}