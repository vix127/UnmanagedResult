// Copyright (c) 2026 Viktor Stojanović. All rights reserved.
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using System;
using System.Diagnostics.CodeAnalysis;

namespace UnmanagedResult;

/// <summary>
/// Represents a result of an operation which can be an actual result or an error code.
/// </summary>
/// <typeparam name="T">The type of the result. Must be an unmanaged type.</typeparam>
/// <typeparam name="TError">
/// The type of the error code. Default value must represent the successful result.
/// </typeparam>
public interface IResult<T, TError>
    where T : unmanaged
    where TError : unmanaged, Enum
{
    /// <summary>
    /// Indicates whether the result is successful.
    /// </summary>
    /// <value>
    /// <see langword="true"/> if the result is successful;
    /// otherwise, <see langword="false"/>.
    /// </value>
    bool IsSuccessful { get; }

    /// <summary>
    /// Gets the error code.
    /// </summary>
    TError Error { get; }

    /// <summary>
    /// Extracts the actual result. Throws if the result represents an error.
    /// </summary>
    /// <exception cref="UndefinedResultException{TError}">The value is unavailable.</exception>
    T Value { get; }

    /// <summary>
    /// Gets a reference to the underlying value.
    /// </summary>
    /// <value>The reference to the result.</value>
    /// <exception cref="UndefinedResultException{TError}">The value is unavailable.</exception>
    [UnscopedRef]
    ref readonly T ValueRef { get; }

    /// <summary>
    /// Returns the value if present; otherwise return default value.
    /// </summary>
    /// <returns>The value, if present, otherwise <c>default</c>.</returns>
    T ValueOrDefault { get; }

    /// <summary>
    /// Attempts to extract the value from the result if it is present.
    /// </summary>
    /// <param name="result">The extracted value.</param>
    /// <returns><see langword="true"/> if the value is present; otherwise, <see langword="false"/>.</returns>
    bool TryGet(out T result);

    /// <summary>
    /// Returns the value if present; otherwise return default value.
    /// </summary>
    /// <param name="defaultValue">The value to be returned if this result is unsuccessful.</param>
    /// <returns>The value, if present, otherwise <paramref name="defaultValue"/>.</returns>
    T Or(T defaultValue);

    /// <summary>
    /// Returns the value if present; otherwise invoke delegate.
    /// </summary>
    /// <param name="defaultFunc">A delegate to be invoked if value is not present.</param>
    /// <returns>The value, if present, otherwise returned from delegate.</returns>
    T OrInvoke(Func<T> defaultFunc);

    /// <summary>
    /// Returns the value if present; otherwise invoke delegate.
    /// </summary>
    /// <param name="defaultFunc">A delegate to be invoked if value is not present.</param>
    /// <returns>The value, if present, otherwise returned from delegate.</returns>
    unsafe T OrInvoke(delegate*<T> defaultFunc);

    /// <summary>
    /// Returns the value if present; otherwise invoke delegate.
    /// </summary>
    /// <param name="defaultFunc">A delegate to be invoked if value is not present.</param>
    /// <returns>The value, if present, otherwise returned from delegate.</returns>
    T OrInvoke(Func<TError, T> defaultFunc);

    /// <summary>
    /// Returns the value if present; otherwise invoke delegate.
    /// </summary>
    /// <param name="defaultFunc">A delegate to be invoked if value is not present.</param>
    /// <returns>The value, if present, otherwise returned from delegate.</returns>
    unsafe T OrInvoke(delegate*<TError, T> defaultFunc);

    /// <summary>
    /// Gets underlying value or throws an exception.
    /// </summary>
    /// <param name="exceptionFactory">The exception factory that accepts the error code.</param>
    /// <returns>The underlying value.</returns>
    /// <exception cref="Exception">The result is unsuccessful.</exception>
    T OrThrow(Func<TError, Exception> exceptionFactory);

    /// <summary>
    /// Gets underlying value or throws an exception.
    /// </summary>
    /// <param name="exceptionFactory">The exception factory that accepts the error code.</param>
    /// <returns>The underlying value.</returns>
    /// <exception cref="Exception">The result is unsuccessful.</exception>
    unsafe T OrThrow(delegate*<TError, Exception> exceptionFactory);

    /// <summary>
    /// If the successful result is present, apply the provided mapping function. If not,
    /// forward the error.
    /// </summary>
    /// <param name="converter">A mapping function to be applied to the value, if present.</param>
    /// <typeparam name="TResult">The type of the mapping function result.</typeparam>
    /// <returns>The conversion result.</returns>
    Result<TResult, TError> Convert<TResult>(Converter<T, TResult> converter)
        where TResult : unmanaged;

    /// <summary>
    /// If successful result is present, apply the provided mapping function. If not,
    /// forward the error.
    /// </summary>
    /// <param name="converter">A mapping function to be applied to the value, if present.</param>
    /// <typeparam name="TResult">The type of the result of the mapping function.</typeparam>
    /// <returns>The conversion result.</returns>
    Result<TResult, TError> Convert<TResult>(Converter<T, Result<TResult, TError>> converter)
        where TResult : unmanaged;

    /// <summary>
    /// If the successful result is present, apply the provided mapping function. If not,
    /// forward the error.
    /// </summary>
    /// <param name="converter">A mapping function to be applied to the value, if present.</param>
    /// <typeparam name="TResult">The type of the mapping function result.</typeparam>
    /// <returns>The conversion result.</returns>
    unsafe Result<TResult, TError> Convert<TResult>(delegate*<T, TResult> converter)
        where TResult : unmanaged;

    /// <summary>
    /// If successful result is present, apply the provided mapping function. If not,
    /// forward the error.
    /// </summary>
    /// <param name="converter">A mapping function to be applied to the value, if present.</param>
    /// <typeparam name="TResult">The type of the result of the mapping function.</typeparam>
    /// <returns>The conversion result.</returns>
    unsafe Result<TResult, TError> Convert<TResult>(delegate*<T, Result<TResult, TError>> converter)
        where TResult : unmanaged;
}
