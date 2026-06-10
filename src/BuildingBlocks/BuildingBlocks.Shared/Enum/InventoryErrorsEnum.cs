namespace BuildingBlocks.Shared.Enum;

public enum InventoryErrorsEnum
{
    Inventory_None = 0,
    Inventory_ItemNotFound,
    Inventory_FullInventory,
    Inventory_CannotEquipItem,
    Inventory_CannotUseItem,
    Inventory_ItemOnCooldown,
    Inventory_NotEnoughSpace,
}