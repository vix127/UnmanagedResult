// Copyright (c) 2026 Viktor Stojanović. All rights reserved.
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnmanagedResult;

/// <summary>
/// Represents a result of operation which can be a actual result or a error code.
/// </summary>
/// <typeparam name="T">The type of the result.</typeparam>
/// <typeparam name="TError">
/// The type of the error code. Default value must represent the successful result.
/// </typeparam>
[StructLayout(LayoutKind.Auto)]
public readonly struct Result<T, TError>
    where TError : unmanaged, Enum
{
    private readonly T value;
    private readonly TError errorCode;

    /// <summary>
    /// Initializes a new successful result.
    /// </summary>
    /// <param name="value">The result value.</param>
    public Result(T value)
    {
        this.value = value;
    }

    /// <summary>
    /// Initializes a new unsuccessful result.
    /// </summary>
    /// <param name="errorCode">The error code.</param>
    public Result(TError errorCode)
    {
        Unsafe.SkipInit(out value);
        this.errorCode = RuntimeHelpers.IsDefault(in errorCode) ?
            throw new ArgumentOutOfRangeException(nameof(errorCode))
            :
            errorCode;
    }

    /// <summary>
    /// Indicates whether the result is successful.
    /// </summary>
    /// <value>
    /// <see langword="true"/> if the result is successful;
    /// otherwise, <see langword="false"/>.
    /// </value>
    public bool IsSuccessful => RuntimeHelpers.IsDefault(in errorCode);

    /// <summary>
    /// Gets the error code.
    /// </summary>
    public TError Error => errorCode;

    /// <summary>
    /// Extracts the actual result. Throws if the result represents an error.
    /// </summary>
    /// <exception cref="UndefinedResultException{TError}">The value is unavailable.</exception>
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
    /// <exception cref="UndefinedResultException{TError}">The value is unavailable.</exception>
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
    /// Returns the value if present; otherwise return default value.
    /// </summary>
    /// <returns>The value, if present, otherwise <c>default</c>.</returns>
    public T ValueOrDefault => value;

    /// <summary>
    /// Attempts to extract the value from the result if it is present.
    /// </summary>
    /// <param name="result">The extracted value.</param>
    /// <returns><see langword="true"/> if the value is present; otherwise, <see langword="false"/>.</returns>
    public bool TryGet(out T result)
    {
        result = value;
        return IsSuccessful;
    }

    /// <summary>
    /// Returns the value if present; otherwise return default value.
    /// </summary>
    /// <param name="defaultValue">The value to be returned if this result is unsuccessful.</param>
    /// <returns>The value, if present, otherwise <paramref name="defaultValue"/>.</returns>
    public T Or(T defaultValue) => IsSuccessful ? value : defaultValue;

    /// <summary>
    /// Returns the value if present; otherwise invoke delegate.
    /// </summary>
    /// <param name="defaultFunc">A delegate to be invoked if value is not present.</param>
    /// <returns>The value, if present, otherwise returned from delegate.</returns>
    public T OrInvoke(Func<T> defaultFunc)
        => IsSuccessful ? value : defaultFunc();

    /// <summary>
    /// Returns the value if present; otherwise invoke delegate.
    /// </summary>
    /// <param name="defaultFunc">A delegate to be invoked if value is not present.</param>
    /// <returns>The value, if present, otherwise returned from delegate.</returns>
    public unsafe T OrInvoke(delegate*<T> defaultFunc)
        => IsSuccessful ? value : defaultFunc();

    /// <summary>
    /// Returns the value if present; otherwise invoke delegate.
    /// </summary>
    /// <param name="defaultFunc">A delegate to be invoked if value is not present.</param>
    /// <returns>The value, if present, otherwise returned from delegate.</returns>
    public T OrInvoke(Func<TError, T> defaultFunc)
        => IsSuccessful ? value : defaultFunc(Error);

    /// <summary>
    /// Returns the value if present; otherwise invoke delegate.
    /// </summary>
    /// <param name="defaultFunc">A delegate to be invoked if value is not present.</param>
    /// <returns>The value, if present, otherwise returned from delegate.</returns>
    public unsafe T OrInvoke(delegate*<TError, T> defaultFunc)
        => IsSuccessful ? value : defaultFunc(Error);

    /// <summary>
    /// Gets underlying value or throws an exception.
    /// </summary>
    /// <param name="exceptionFactory">The exception factory that accepts the error code.</param>
    /// <returns>The underlying value.</returns>
    /// <exception cref="Exception">The result is unsuccessful.</exception>
    public T OrThrow(Func<TError, Exception> exceptionFactory)
        => IsSuccessful ? value : throw exceptionFactory(Error);

    /// <summary>
    /// Gets underlying value or throws an exception.
    /// </summary>
    /// <param name="exceptionFactory">The exception factory that accepts the error code.</param>
    /// <returns>The underlying value.</returns>
    /// <exception cref="Exception">The result is unsuccessful.</exception>
    public unsafe T OrThrow(delegate*<TError, Exception> exceptionFactory)
        => IsSuccessful ? value : throw exceptionFactory(Error);

    /// <summary>
    /// If the successful result is present, apply the provided mapping function. If not,
    /// forward the error.
    /// </summary>
    /// <param name="converter">A mapping function to be applied to the value, if present.</param>
    /// <typeparam name="TResult">The type of the mapping function result.</typeparam>
    /// <returns>The conversion result.</returns>
    public Result<TResult, TError> Convert<TResult>(Converter<T, TResult> converter)
        => IsSuccessful ? new(converter(value)) : new(Error);

    /// <summary>
    /// If successful result is present, apply the provided mapping function. If not,
    /// forward the error.
    /// </summary>
    /// <param name="converter">A mapping function to be applied to the value, if present.</param>
    /// <typeparam name="TResult">The type of the result of the mapping function.</typeparam>
    /// <returns>The conversion result.</returns>
    public Result<TResult, TError> Convert<TResult>(Converter<T, Result<TResult, TError>> converter)
        => IsSuccessful ? converter(value) : new(Error);

    /// <summary>
    /// If the successful result is present, apply the provided mapping function. If not,
    /// forward the error.
    /// </summary>
    /// <param name="converter">A mapping function to be applied to the value, if present.</param>
    /// <typeparam name="TResult">The type of the mapping function result.</typeparam>
    /// <returns>The conversion result.</returns>
    public unsafe Result<TResult, TError> Convert<TResult>(delegate*<T, TResult> converter)
        => IsSuccessful ? new(converter(value)) : new(Error);

    /// <summary>
    /// If successful result is present, apply the provided mapping function. If not,
    /// forward the error.
    /// </summary>
    /// <param name="converter">A mapping function to be applied to the value, if present.</param>
    /// <typeparam name="TResult">The type of the result of the mapping function.</typeparam>
    /// <returns>The conversion result.</returns>
    public unsafe Result<TResult, TError> Convert<TResult>(delegate*<T, Result<TResult, TError>> converter)
        => IsSuccessful ? converter(value) : new(Error);

    /// <summary>
    /// Ensures that this result represents a successful operation.
    /// </summary>
    /// <exception cref="UndefinedResultException{TError}">Thrown when this result represents a failure.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [StackTraceHidden]
    private void Validate()
    {
        if (!IsSuccessful)
            throw new UndefinedResultException<TError>(Error);
    }

    /// <summary>
    /// Returns the value if present; otherwise return default value.
    /// </summary>
    /// <param name="result">The result to check.</param>
    /// <param name="defaultValue">The value to be returned if this result is unsuccessful.</param>
    /// <returns>The value, if present, otherwise <paramref name="defaultValue"/>.</returns>
    public static T operator |(in Result<T, TError> result, T defaultValue)
        => result.Or(defaultValue);

    /// <summary>
    /// Tries to return successful result.
    /// </summary>
    /// <param name="x">The first result.</param>
    /// <param name="y">The second result.</param>
    /// <returns>The first successful result.</returns>
    public static Result<T, TError> operator |(in Result<T, TError> x, in Result<T, TError> y)
        => x.IsSuccessful ? x : y;

    /// <summary>
    /// Converts value into the result.
    /// </summary>
    /// <param name="result">The result to be converted.</param>
    /// <returns>The result representing <paramref name="result"/> value.</returns>
    public static implicit operator Result<T, TError>(T result) => new(result);

    /// <summary>
    /// Converts this result into <see cref="Result{T}"/>.
    /// </summary>
    /// <returns>The converted result.</returns>
    public Result<T> ToResult() => IsSuccessful ? new(value) : new(new UndefinedResultException<TError>(Error));

    /// <summary>
    /// Converts the result into <see cref="Optional{T}"/>.
    /// </summary>
    /// <returns>Option monad representing value in this monad.</returns>
    public Optional<T> TryGet() => IsSuccessful ? new(value) : Optional<T>.None;

    /// <summary>
    /// Gets boxed representation of the result.
    /// </summary>
    /// <returns>The boxed representation of the result.</returns>
    public Result<object?, TError> Box() => IsSuccessful ? new(value) : new(Error);

    /// <summary>
    /// Returns textual representation of this object.
    /// </summary>
    /// <returns>The textual representation of this object.</returns>
    public override string? ToString()
        => IsSuccessful ? (value is null ? null : value.ToString()) : errorCode.ToString();

    /// <summary>
    /// Attempts to extract the value from the result.
    /// </summary>
    /// <param name="result">The result.</param>
    /// <returns>The extracted value.</returns>
    /// <exception cref="UndefinedResultException{TError}">The value is unavailable.</exception>
    public static explicit operator T(in Result<T, TError> result) => result.Value;

    /// <summary>
    /// Indicates that both results are successful.
    /// </summary>
    /// <param name="left">The first result to check.</param>
    /// <param name="right">The second result to check.</param>
    /// <returns><see langword="true"/> if both results are successful; otherwise, <see langword="false"/>.</returns>
    public static bool operator &(in Result<T, TError> left, in Result<T, TError> right) => left.IsSuccessful && right.IsSuccessful;

    /// <summary>
    /// Checks whether the result has no value.
    /// </summary>
    /// <param name="result">The result to check.</param>
    /// <returns><see langword="true"/> if this result has no value; otherwise, <see langword="false"/>.</returns>
    public static bool operator !(in Result<T, TError> result) => !result.IsSuccessful;

    /// <summary>
    /// Checks whether the result has value.
    /// </summary>
    /// <param name="result">The result to check.</param>
    /// <returns><see langword="true"/> if this result has value; otherwise, <see langword="false"/>.</returns>
    public static bool operator true(in Result<T, TError> result) => result.IsSuccessful;

    /// <summary>
    /// Checks whether the result has no value.
    /// </summary>
    /// <param name="result">The result to check.</param>
    /// <returns><see langword="true"/> if this result has no value; otherwise, <see langword="false"/>.</returns>
    public static bool operator false(in Result<T, TError> result) => !result;
}