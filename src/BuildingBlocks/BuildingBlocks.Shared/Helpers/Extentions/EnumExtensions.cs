namespace BuildingBlocks.Shared.Helpers.Extentions;

public static class EnumExtensions
{
    public static string ToErrorString(this System.Enum value)
    {
        return value.ToString().ToUpperInvariant();
    }
}