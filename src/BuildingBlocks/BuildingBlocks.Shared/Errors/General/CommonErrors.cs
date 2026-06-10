using BuildingBlocks.Shared.Enum;
using BuildingBlocks.Shared.Results;

namespace BuildingBlocks.Shared.Errors.General;

public static class CommonErrors
{
    public static readonly Error NotFound = new(CommonErrorsEnum.Common_NotFound.ToString(), "The requested resource was not found.");
    public static readonly Error InvalidInput = new(CommonErrorsEnum.Common_InvalidInput.ToString(), "The provided input is invalid.");
    public static readonly Error Unauthorized = new(CommonErrorsEnum.Common_Unauthorized.ToString(), "The request is not authorized.");
    public static readonly Error Forbidden = new(CommonErrorsEnum.Common_Forbidden.ToString(), "The request is forbidden.");
    public static readonly Error Conflict = new(CommonErrorsEnum.Common_Conflict.ToString(), "The request conflicts with the current state.");
    public static readonly Error InternalServerError = new(CommonErrorsEnum.Common_InternalServerError.ToString(), "An internal server error occurred.");
}