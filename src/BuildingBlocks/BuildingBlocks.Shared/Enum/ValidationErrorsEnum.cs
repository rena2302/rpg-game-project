namespace BuildingBlocks.Shared.Enum;

public enum ValidationErrorsEnum
{
    Validation_None = 0,
    Validation_InvalidInput,
    Validation_RequiredField,
    Validation_StringLengthExceeded,
    Validation_OutOfRange,
    Validation_PatternMismatch,
}