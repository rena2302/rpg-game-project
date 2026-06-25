using BuildingBlocks.Shared.Constants;

namespace BuildingBlocks.Shared.Helpers.Combat;

public static class DamageCalculator
{
    public static int CalculateDamage(int baseDamage, double criticalChance, double criticalMultiplier, int defense)
    {
        if (RandomHelper.Chance(criticalChance))
        {
            return (int)(baseDamage * criticalMultiplier);
        }
        return Math.Max(CombatConstants.MinDamage, baseDamage - defense);
    }
}