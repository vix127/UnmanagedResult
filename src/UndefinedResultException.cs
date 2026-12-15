using System;

namespace UnmanagedResult;

/// <summary>
/// Indicates that the result of the operation is unavailable.
/// </summary>
/// <typeparam name="TError">The type of the error code.</typeparam>
public sealed class UndefinedResultException<TError> : Exception
    where TError : unmanaged, Enum
{
    internal UndefinedResultException(TError errorCode)
        : base($"The result is undefined. Error code: {errorCode}.")
        => ErrorCode = errorCode;

    /// <summary>
    /// Gets the error code associated with the exception.
    /// </summary>
    public TError ErrorCode { get; }
}
