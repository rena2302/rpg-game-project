using BuildingBlocks.Shared.ValueObjects.Base;

namespace BuildingBlocks.Shared.ValueObjects.Economy;

public sealed class Gold : ValueObject
{
    public int Amount { get; }

    public Gold(int amount)
    {
        Amount = Math.Max(0, amount);
    }

    public Gold Add(int amount)
    {
        if (amount < 0)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Amount to add cannot be negative.");
        }

        var newAmount = Amount + amount;
        return new Gold(newAmount);
    }
    
    public Gold Subtract(int amount)
    {
        if (amount < 0)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Amount to subtract cannot be negative.");
        }

        var newAmount = Amount - amount;
        return new Gold(newAmount);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Amount;
    }
}