namespace BuildingBlocks.Shared.Results;

public class ValidationResult : Result
{
    public IEnumerable<Error> Errors { get; }

    public ValidationResult(IEnumerable<Error> errors)
        : base(false, errors.FirstOrDefault())
    {
        Errors = errors;
    }

    public static ValidationResult Failure(IEnumerable<Error> errors) => new(errors);
}