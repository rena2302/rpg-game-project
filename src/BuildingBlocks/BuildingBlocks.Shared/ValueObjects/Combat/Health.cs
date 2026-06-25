using BuildingBlocks.Shared.ValueObjects.Base;

namespace BuildingBlocks.Shared.ValueObjects.Combat;
public sealed class Health : ValueObject
{
    public int Current { get; }
    public int Maximum { get;}

    public Health(int current, int maximum)
    {
        if (current < 0 || maximum <= 0 || current > maximum)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Invalid health values.");
        }

        Current = current;
        Maximum = maximum;
    }
    
    public Health TakeDamage(int damage)
    {
        if (damage < 0)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Damage cannot be negative.");
        }

        int newCurrent = Math.Max(0, Current - damage);
        return new Health(newCurrent, Maximum);
    }
    
    public Health Heal(int amount)
    {
        if (amount < 0)
        {
            //TODO: implement custom exceptions or result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Heal amount cannot be negative.");
        }

        int newCurrent = Math.Min(Current + amount, Maximum);
        return new Health(newCurrent, Maximum);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Current;
        yield return Maximum;
    }
}