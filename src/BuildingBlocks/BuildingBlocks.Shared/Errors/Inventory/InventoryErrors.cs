using BuildingBlocks.Shared.Enum;
using BuildingBlocks.Shared.Results;

namespace BuildingBlocks.Shared.Errors;

public static class InventoryErrors
{
    public static Error InventoryNotFound => new(InventoryErrorsEnum.Inventory_None.ToString(), "Inventory not found.");
    public static Error ItemNotFound => new(InventoryErrorsEnum.Inventory_ItemNotFound.ToString(), "Item not found.");
    public static Error FullInventory => new(InventoryErrorsEnum.Inventory_FullInventory.ToString(), "Inventory is full.");
    public static Error CannotEquipItem => new(InventoryErrorsEnum.Inventory_CannotEquipItem.ToString(), "Cannot equip item.");
    public static Error CannotUseItem => new(InventoryErrorsEnum.Inventory_CannotUseItem.ToString(), "Cannot use item.");
    public static Error ItemOnCooldown => new(InventoryErrorsEnum.Inventory_ItemOnCooldown.ToString(), "Item is on cooldown.");
    public static Error NotEnoughSpace => new(InventoryErrorsEnum.Inventory_NotEnoughSpace.ToString(), "Not enough space in inventory.");
}