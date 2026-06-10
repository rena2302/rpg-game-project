using BuildingBlocks.Shared.Enum;
using BuildingBlocks.Shared.Results;

namespace BuildingBlocks.Shared.Errors;

public static class CombatErrors
{
    public static Error NotEnoughMana => new(CombatErrorsEnum.Combat_NotEnoughMana.ToString(), "Not enough mana to perform the action.");
    public static Error TargetOutOfRange => new(CombatErrorsEnum.Combat_TargetOutOfRange.ToString(), "The target is out of range.");
    public static Error TargetDefeated => new(CombatErrorsEnum.Combat_TargetDefeated.ToString(), "The target has been defeated.");
    public static Error BattleFinished => new(CombatErrorsEnum.Combat_BattleFinished.ToString(), "The battle has already finished.");
    public static Error PlayerDefeated => new(CombatErrorsEnum.Combat_PlayerDefeated.ToString(), "The player has been defeated."); 
}