namespace BuildingBlocks.Shared.Helpers;

public static class RandomHelper
{
    private static readonly Random _random = new();

    public static int Next(int minValue, int maxValue)
    {
        return _random.Next(minValue, maxValue);
    }
}