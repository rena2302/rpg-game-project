using BuildingBlocks.Shared.ValueObjects.Base;

namespace BuildingBlocks.Shared.ValueObjects.Time;

public sealed class Cooldown : ValueObject
{
    public TimeSpan Duration { get; }
    public DateTime StartTime { get; }

    public Cooldown(TimeSpan duration)
    {
        Duration = duration;
        StartTime = DateTime.UtcNow;
    }

    public bool IsActive => DateTime.UtcNow < StartTime + Duration;

    public TimeSpan RemainingTime => IsActive ? (StartTime + Duration - DateTime.UtcNow) : TimeSpan.Zero;

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Duration;
        yield return StartTime;
    }
}