namespace Flashdrop.Domain.Common;

/// <summary>
/// Outcome of an operation that returns data: either a value or an error.
/// </summary>
public sealed class Result<T> : Result
{
    private readonly T? _value;

    internal Result(T? value, bool isSuccess, Error error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    /// <summary>
    /// The data of a successful result. Check <see cref="Result.IsSuccess"/> before reading it.
    /// </summary>
    /// <exception cref="InvalidOperationException">The result is a failure, so there is no value.</exception>
    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException($"Cannot read the value of a failed result. Error: {Error.Code}.");
}
