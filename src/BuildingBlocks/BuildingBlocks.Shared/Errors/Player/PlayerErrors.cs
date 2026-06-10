using BuildingBlocks.Shared.Enum;
using BuildingBlocks.Shared.Results;

namespace BuildingBlocks.Shared.Errors;

public static class PlayerErrors
{
    public static Error PlayerNotFound => new(PlayerErrorsEnum.Player_NotFound.ToString(), "Player not found.");
    public static Error PlayerAlreadyExists => new(PlayerErrorsEnum.Player_AlreadyExists.ToString(), "Player already exists.");
    public static Error LevelTooLow => new(PlayerErrorsEnum.Player_LevelTooLow.ToString(), "Player level is too low.");
    public static Error LevelTooHigh => new(PlayerErrorsEnum.Player_LevelTooHigh.ToString(), "Player level is too high.");
    public static Error NameAlreadyTaken => new(PlayerErrorsEnum.Player_NameAlreadyTaken.ToString(), "Player name is already taken.");
}