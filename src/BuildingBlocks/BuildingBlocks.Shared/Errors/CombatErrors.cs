using BuildingBlocks.Shared.Results;

namespace BuildingBlocks.Shared.Errors;

public static class CombatErrors
{
    public static Error NotEnoughMana => new("Combat.NotEnoughMana", "Not enough mana to perform the action.");
    public static Error TargetOutOfRange => new("Combat.TargetOutOfRange", "The target is out of range.");
    public static Error InvalidAction => new("Combat.InvalidAction", "The action is invalid in the current context.");
}