using FluentValidation.Results;

namespace HR.LeaveManagement.Application.Exceptions;

public class ValidationException : Exception
{
    public List<string> Errors { get; } = new();

    public ValidationException(ValidationResult validationResult)
        : base("Validation failed")
    {
        foreach (var error in validationResult.Errors)
        {
            Errors.Add(error.ErrorMessage);
        }
    }
}