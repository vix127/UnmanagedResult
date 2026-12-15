using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;

namespace UnmanagedResult;

/// <summary>
/// Represents a result of operation which can be the actual result or exception.
/// </summary>
/// <typeparam name="T">The type of the value stored in the Result monad.</typeparam>
[StructLayout(LayoutKind.Auto)]
public readonly struct Result<T>
{
    private readonly T value;
    private readonly ExceptionDispatchInfo? exception;

    /// <summary>
    /// Initializes a new successful result.
    /// </summary>
    /// <param name="value">The value to be stored as result.</param>
    public Result(T value) => this.value = value;

    /// <summary>
    /// Initializes a new unsuccessful result.
    /// </summary>
    /// <param name="error">The exception representing error. Cannot be <see langword="null"/>.</param>
    public Result(Exception error)
        : this(ExceptionDispatchInfo.Capture(error))
    {
    }

    private Result(ExceptionDispatchInfo dispatchInfo)
    {
        Unsafe.SkipInit(out value);
        exception = dispatchInfo;
    }

    /// <summary>
    /// Indicates that the result is successful.
    /// </summary>
    /// <value><see langword="true"/> if this result is successful; otherwise, <see langword="false"/>.</value>
    public bool IsSuccessful => exception is null;

    /// <summary>
    /// Extracts the actual result.
    /// </summary>
    /// <exception cref="Exception">This result is not successful.</exception>
    public T Value
    {
        get
        {
            Validate();
            return value;
        }
    }

    /// <summary>
    /// Gets a reference to the underlying value.
    /// </summary>
    /// <value>The reference to the result.</value>
    /// <exception cref="Exception">The result is unavailable.</exception>
    [UnscopedRef]
    public ref readonly T ValueRef
    {
        get
        {
            Validate();
            return ref value;
        }
    }

    /// <summary>
    /// Gets the value if present; otherwise returns the default value.
    /// </summary>
    /// <value>The value, if present, otherwise <c>default</c>.</value>
    public T? ValueOrDefault => value;

    /// <summary>
    /// Gets the exception associated with this result.
    /// </summary>
    public Exception? Error => exception?.SourceException;

    [StackTraceHidden]
    private void Validate() => exception?.Throw();

    /// <summary>
    /// Attempts to extract value from the result if it is present.
    /// </summary>
    /// <param name="result">Extracted value.</param>
    /// <returns><see langword="true"/> if value is present; otherwise, <see langword="false"/>.</returns>
    public bool TryGet([MaybeNullWhen(false)] out T result)
    {
        result = value;
        return IsSuccessful;
    }

    /// <summary>
    /// Returns the value if present; otherwise returns the default value.
    /// </summary>
    /// <param name="defaultValue">The value to be returned if this result is unsuccessful.</param>
    /// <returns>The value, if present, otherwise <paramref name="defaultValue"/>.</returns>
    public T? Or(T? defaultValue) => IsSuccessful ? value : defaultValue;

    /// <summary>
    /// Returns the value if present; otherwise invokes the delegate.
    /// </summary>
    /// <param name="defaultFunc">A delegate to be invoked if value is not present.</param>
    /// <returns>The value, if present, otherwise returned from delegate.</returns>
    public T OrInvoke(Func<T> defaultFunc)
        => IsSuccessful ? value : defaultFunc();

    /// <summary>
    /// Returns the value if present; otherwise invokes the delegate.
    /// </summary>
    /// <param name="defaultFunc">A delegate to be invoked if value is not present.</param>
    /// <returns>The value, if present, otherwise returned from delegate.</returns>
    public T OrInvoke(Func<Exception, T> defaultFunc)
        => IsSuccessful ? value : defaultFunc(Error!);

    /// <summary>
    /// Returns textual representation of this object.
    /// </summary>
    /// <returns>The textual representation of this object.</returns>
    public override string? ToString()
    {
        if (!IsSuccessful)
            return exception!.SourceException.ToString();

        return value is null ? null : value.ToString();
    }

    /// <summary>
    /// Returns the value if present; otherwise returns default value.
    /// </summary>
    /// <param name="result">The result to check.</param>
    /// <param name="defaultValue">The value to be returned if this result is unsuccessful.</param>
    /// <returns>The value, if present, otherwise <paramref name="defaultValue"/>.</returns>
    public static T? operator |(in Result<T> result, T? defaultValue)
        => result.Or(defaultValue);

    /// <summary>
    /// Tries to return successful result.
    /// </summary>
    /// <param name="x">The first result.</param>
    /// <param name="y">The second result.</param>
    /// <returns>The first successful result.</returns>
    public static Result<T> operator |(in Result<T> x, in Result<T> y)
        => x.IsSuccessful ? x : y;

    /// <summary>
    /// Converts value into the result.
    /// </summary>
    /// <param name="result">The value to be converted.</param>
    /// <returns>The result representing <paramref name="result"/> value.</returns>
    public static implicit operator Result<T>(T result) => new(result);

    /// <summary>
    /// Extracts the value from the result.
    /// </summary>
    /// <param name="result">The result object.</param>
    /// <returns>The extracted value.</returns>
    /// <exception cref="Exception">The result is unsuccessful.</exception>
    public static explicit operator T(in Result<T> result) => result.Value;

    /// <summary>
    /// Indicates that both results are successful.
    /// </summary>
    /// <param name="left">The first result to check.</param>
    /// <param name="right">The second result to check.</param>
    /// <returns><see langword="true"/> if both results are successful; otherwise, <see langword="false"/>.</returns>
    public static bool operator &(in Result<T> left, in Result<T> right) => left.IsSuccessful && right.IsSuccessful;

    /// <summary>
    /// Checks whether the result has no value.
    /// </summary>
    /// <param name="result">The result to check.</param>
    /// <returns><see langword="true"/> if this result has no value; otherwise, <see langword="false"/>.</returns>
    public static bool operator !(in Result<T> result) => result.exception is not null;

    /// <summary>
    /// Checks whether the result has value.
    /// </summary>
    /// <param name="result">The result to check.</param>
    /// <returns><see langword="true"/> if this result has value; otherwise, <see langword="false"/>.</returns>
    public static bool operator true(in Result<T> result) => result.IsSuccessful;

    /// <summary>
    /// Checks whether the result has no value.
    /// </summary>
    /// <param name="result">The result to check.</param>
    /// <returns><see langword="true"/> if this result has no value; otherwise, <see langword="false"/>.</returns>
    public static bool operator false(in Result<T> result) => !result;
}
