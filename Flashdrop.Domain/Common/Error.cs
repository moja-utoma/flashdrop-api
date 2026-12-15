namespace Flashdrop.Domain.Common;

/// <summary>
/// Describes why an operation failed in an expected way.
/// </summary>
/// <param name="Code">Stable, machine-readable identifier, e.g. "Sale.NotFound".</param>
/// <param name="Message">Human-readable explanation.</param>
/// <param name="Type">Category of the failure. The API layer uses it to pick an HTTP status code.</param>
public sealed record Error(string Code, string Message, ErrorType Type)
{
    /// <summary>
    /// The "no error" value carried by successful results.
    /// </summary>
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);

    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);
    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);
    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);
}

public enum ErrorType
{
    None,
    NotFound,
    Validation,
    Conflict
}
