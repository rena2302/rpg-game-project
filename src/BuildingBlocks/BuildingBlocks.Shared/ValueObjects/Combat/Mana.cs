using BuildingBlocks.Shared.ValueObjects.Base;

namespace BuildingBlocks.Shared.ValueObjects.Combat;
public sealed class Mana : ValueObject
{
    public int Current { get; private set; }
    public int Max { get; private set; }

    public Mana(int current, int max)
    {
        if (current < 0 || max <= 0 || current > max)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Invalid mana values.");
        }

        Current = current;
        Max = max;
    }

    public bool HasEnoughMana(int amount)
    {
        if (amount < 0)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Mana amount cannot be negative.");
        }

        return Current >= amount;
    }

    public Mana Consume(int amount)
    {
        if (amount < 0)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Consume amount cannot be negative.");
        }

        if (Current < amount)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new InvalidOperationException("Not enough mana to consume.");
        }

        int newCurrent = Current - amount;
        return new Mana(newCurrent, Max);
    }

    public Mana Regenerate(int amount)
    {
        if (amount < 0)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Regenerate amount cannot be negative.");
        }

        int newCurrent = Math.Min(Current + amount, Max);
        return new Mana(newCurrent, Max);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Current;
        yield return Max;
    }
}