namespace BuildingBlocks.Shared.Helpers.Random;

public static class LootRandomizer
{
    public static bool RollDrop(double dropChance)
    {
        return RandomHelper.Chance(dropChance);
    }
}