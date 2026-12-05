namespace DealerPortal.Domain.Common;

public sealed record Error(string Code, string Message);

public sealed class Result<T>
{
    private readonly T? _value;
    private readonly Error? _error;
    private Result(T value) { _value = value; IsSuccess = true; }
    private Result(Error error) { _error = error; }
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T Value => IsSuccess ? _value! : throw new InvalidOperationException("No value.");
    public Error Error => IsFailure ? _error! : throw new InvalidOperationException("No error.");
    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(Error error) => new(error);
}
