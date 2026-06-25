using BuildingBlocks.Shared.Constants;

namespace BuildingBlocks.Shared.Helpers.Combat;

public static class CriticalCalculator
{
    public static double CalculateCriticalChance(double baseCriticalChance)
    {
        return RandomHelper.Chance(baseCriticalChance) ? baseCriticalChance : 0;
    }
}