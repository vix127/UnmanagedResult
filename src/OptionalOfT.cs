using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace UnmanagedResult;

/// <summary>
/// Represents an optional value.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
[StructLayout(LayoutKind.Auto)]
public readonly struct Optional<T>
{
    private readonly T value;
    private readonly bool hasValue;

    /// <summary>
    /// Initializes a new optional value.
    /// </summary>
    /// <param name="value">The value.</param>
    public Optional(T value)
    {
        this.value = value;
        hasValue = true;
    }

    /// <summary>
    /// Gets an empty optional value.
    /// </summary>
    public static Optional<T> None => default;

    /// <summary>
    /// Indicates that this optional contains a value.
    /// </summary>
    /// <value><see langword="true"/> if this optional contains a value; otherwise, <see langword="false"/>.</value>
    public bool HasValue => hasValue;

    /// <summary>
    /// Gets the value if present; otherwise throws an exception.
    /// </summary>
    /// <exception cref="InvalidOperationException">The value is unavailable.</exception>
    public T Value => hasValue ? value : throw new InvalidOperationException("The optional value is unavailable.");

    /// <summary>
    /// Gets the value if present; otherwise returns the default value.
    /// </summary>
    /// <returns>The value, if present, otherwise <c>default</c>.</returns>
    public T? ValueOrDefault => hasValue ? value : default;

    /// <summary>
    /// Attempts to extract the value if it is present.
    /// </summary>
    /// <param name="result">The extracted value.</param>
    /// <returns><see langword="true"/> if the value is present; otherwise, <see langword="false"/>.</returns>
    public bool TryGet([MaybeNullWhen(false)] out T result)
    {
        result = value;
        return hasValue;
    }

    /// <summary>
    /// Returns the value if present; otherwise returns the default value.
    /// </summary>
    /// <param name="defaultValue">The value to be returned if this optional is empty.</param>
    /// <returns>The value, if present, otherwise <paramref name="defaultValue"/>.</returns>
    public T? Or(T? defaultValue) => hasValue ? value : defaultValue;

    /// <summary>
    /// Returns the value if present; otherwise invokes the delegate.
    /// </summary>
    /// <param name="defaultFunc">A delegate to be invoked if value is not present.</param>
    /// <returns>The value, if present, otherwise returned from delegate.</returns>
    public T OrInvoke(Func<T> defaultFunc) => hasValue ? value : defaultFunc();

    /// <summary>
    /// Converts the value into the optional.
    /// </summary>
    /// <param name="value">The value to be converted.</param>
    /// <returns>The optional value.</returns>
    public static implicit operator Optional<T>(T value) => new(value);

    /// <summary>
    /// Extracts the value from the optional.
    /// </summary>
    /// <param name="optional">The optional value.</param>
    /// <returns>The extracted value.</returns>
    /// <exception cref="InvalidOperationException">The value is unavailable.</exception>
    public static explicit operator T(in Optional<T> optional) => optional.Value;

    /// <summary>
    /// Returns textual representation of this object.
    /// </summary>
    /// <returns>The textual representation of this object.</returns>
    public override string? ToString()
        => hasValue ? value?.ToString() : string.Empty;
}
