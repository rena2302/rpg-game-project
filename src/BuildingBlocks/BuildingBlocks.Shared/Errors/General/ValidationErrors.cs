using BuildingBlocks.Shared.Enum;
using BuildingBlocks.Shared.Results;

namespace BuildingBlocks.Shared.Errors;

public static class ValidationErrors
{
    public static Error InvalidInput(string message) => new(ValidationErrorsEnum.Validation_InvalidInput.ToString(), message);
    public static Error RequiredField(string message) => new(ValidationErrorsEnum.Validation_RequiredField.ToString(), message);
    public static Error StringLengthExceeded(string message) => new(ValidationErrorsEnum.Validation_StringLengthExceeded.ToString(), message);
    public static Error OutOfRange(string message) => new(ValidationErrorsEnum.Validation_OutOfRange.ToString(), message);
    public static Error PatternMismatch(string message) => new(ValidationErrorsEnum.Validation_PatternMismatch.ToString(), message);
}