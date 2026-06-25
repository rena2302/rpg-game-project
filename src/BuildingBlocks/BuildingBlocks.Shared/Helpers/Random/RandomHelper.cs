
namespace BuildingBlocks.Shared.Helpers;

public static class RandomHelper
{
    private static readonly System.Random _random = new();

    public static int Next(int minValue, int maxValue)
    {
        return _random.Next(minValue, maxValue);
    }

    public static double NextDouble()
    {
        return _random.NextDouble();
    }

    public static bool Chance(double percentage)
    {
        return _random.NextDouble() < percentage / 100.0;
    }
}