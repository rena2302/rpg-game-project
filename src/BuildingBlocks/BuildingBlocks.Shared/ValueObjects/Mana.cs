using BuildingBlocks.Shared.Errors;
using BuildingBlocks.Shared.Results;

namespace BuildingBlocks.Shared.ValueObjects;

public sealed class Mana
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

    public void Consume(int amount)
    {
        if (amount < 0)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Consumption amount must be a non-negative value.");
        }

        Current = Math.Max(Current - amount, 0);
    }

    public void Restore(int amount)
    {
        if (amount < 0)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Restore amount must be a non-negative value.");
        }

        Current = Math.Min(Current + amount, Max);
    }
}