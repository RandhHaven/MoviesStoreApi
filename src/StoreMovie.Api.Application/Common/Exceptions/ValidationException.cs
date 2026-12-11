namespace StoreMovie.Api.Application.Common.Exceptions;

using FluentValidation.Results;

public class ValidationException : Exception
{
    public ValidationException()
        : base("One or more validation failures have occurred.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : this()
    {
        Errors = ToErrors(failures);
    }

    /// <summary>
    /// Error de validación detectado por otra excepción (por ejemplo, un índice único de la base),
    /// que se conserva en <see cref="Exception.InnerException"/> para el diagnóstico.
    /// </summary>
    public ValidationException(IEnumerable<ValidationFailure> failures, Exception innerException)
        : base("One or more validation failures have occurred.", innerException)
    {
        Errors = ToErrors(failures);
    }

    public IDictionary<string, string[]> Errors { get; }

    private static IDictionary<string, string[]> ToErrors(IEnumerable<ValidationFailure> failures)
    {
        return failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
    }
}