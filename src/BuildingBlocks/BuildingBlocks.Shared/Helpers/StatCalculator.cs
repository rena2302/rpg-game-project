namespace BuildingBlocks.Shared.Helpers;

public static class StatCalculator
{

    //TODO: Implement more complex stat calculations based on game mechanics, character attributes, and item effects.
    public static int CalculateDamage(int attackPower, int defensePower)
    {
        // Simple damage calculation formula
        return Math.Max(0, attackPower - defensePower);
    }

    public static int CalculateExperiencePoints(int level, int baseXP)
    {
        // Experience points calculation based on level and base XP
        return baseXP * level;
    }
}