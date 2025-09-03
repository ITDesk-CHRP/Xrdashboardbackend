using FluentValidation.Results;

namespace Vrms.Common.Error.Exceptions;

public class ValidationErrorException : Exception
{
    public ValidationErrorException() : base("One or more validations occured")
    {
        Errors = new List<string>();
    }

    public ValidationErrorException(List<ValidationFailure> failures) : this()
    {
        foreach (var failure in failures) Errors.Add(failure.ErrorMessage);
    }

    public List<string> Errors { get; set; }
}