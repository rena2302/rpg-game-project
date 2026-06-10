namespace BuildingBlocks.Shared.ValueObjects;

public sealed class Health
{
    public int Current { get; private set; }
    public int Maximum { get; private set; }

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

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            //TODO: implement result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Damage must be a non-negative value.");
        }

        Current = Math.Max(Current - damage, 0);
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            //TODO: implement result pattern for error handling instead of throwing exceptions.
            throw new ArgumentException("Heal amount must be a non-negative value.");
        }

        Current = Math.Min(Current + amount, Maximum);
    }
}