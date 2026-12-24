# UnmanagedResult

Allocation-free `Result<T, TError>` and error types for .NET, designed for high-performance error handling without managed heap allocations.

[![NuGet](https://img.shields.io/nuget/v/UnmanagedResult)](https://www.nuget.org/packages/UnmanagedResult)
[![CI](https://github.com/vix127/UnmanagedResult/actions/workflows/dotnet.yml/badge.svg)](https://github.com/vix127/UnmanagedResult/actions/workflows/dotnet.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

## Features

- **Zero allocations** — `Result<T, TError>` is a readonly struct backed by unmanaged value and error types; error paths use `Unsafe.SkipInit` and never box.
- **Unmanaged values only** — `T : unmanaged` ensures the result is unmanaged: it contains no managed references, so reference types, nullable value types, and structs with reference fields are not allowed.
- **Type-safe error codes** — `TError : unmanaged, Enum`, with the enum's default value (`0`) reserved for success.
- **Value access without hidden costs** — `Value`, `ref readonly ValueRef`, `ValueOrDefault`, and `TryGet`.
- **Functional helpers** — `Or`, `OrInvoke`, `OrThrow`, and `Convert`, including function pointer overloads for allocation-free callbacks.
- **Operator support** — implicit conversion from `T`, explicit conversion to `T`, coalescing (`|`), logical AND (`&`), and boolean context (`!`, `true`, `false`).
- **Interface abstraction** — `Result<T, TError>` implements `IResult<T, TError>` for code that depends on the result contract rather than the concrete struct.
- **Focused** — a single library targeting .NET 11.0.

## Installation

```bash
dotnet add package UnmanagedResult
```

Or add a package reference to your project:

```xml
<PackageReference Include="UnmanagedResult" Version="0.4.0" />
```

## Quick start

Define an error enum where the default value (`0`) means success, and return results from your operation:

```csharp
using UnmanagedResult;

enum ParseError
{
    None = 0,
    Empty,
    InvalidNumber
}

static class Parser
{
    public static Result<int, ParseError> Parse(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return new Result<int, ParseError>(ParseError.Empty);
        }

        return int.TryParse(input, out var value)
            ? new Result<int, ParseError>(value)
            : new Result<int, ParseError>(ParseError.InvalidNumber);
    }
}
```

Use the result:

```csharp
using UnmanagedResult;

var parsed = Parser.Parse("42");

if (parsed)
{
    Console.WriteLine(parsed.Value); // 42
}

// Check for failure and inspect the error code
var failed = Parser.Parse("abc");
if (!failed.IsSuccessful)
{
    Console.WriteLine(failed.Error); // InvalidNumber
}

// Fallbacks that do not throw
int number = failed.Or(-1);                         // -1
int mapped = failed.OrInvoke(err => err == ParseError.Empty ? 0 : -2); // -2
int fallback = failed | 100;                        // 100

// Explicit value access throws UndefinedResultException<TError> on failure
try
{
    int value = failed.Value;
}
catch (UndefinedResultException<ParseError> ex)
{
    Console.WriteLine(ex.ErrorCode); // InvalidNumber
}

// Convert the success value (TResult must also be unmanaged) and forward the error unchanged
var doubled = parsed.Convert(n => n * 2L);
if (doubled.IsSuccessful)
{
    Console.WriteLine(doubled.Value); // 84
}
```

## API overview

`Result<T, TError>` requires `T : unmanaged` and `TError : unmanaged, Enum`, and implements `IResult<T, TError>`.

### Interface

`IResult<T, TError>` exposes the inspection, value access, fallback, and transformation members listed below. Constructors and operators remain available only on the concrete `Result<T, TError>` type.

> Casting a `Result<T, TError>` to `IResult<T, TError>` boxes the struct. Use `Result<T, TError>` directly on allocation-sensitive paths.

### Construction

| Expression | Description |
| --- | --- |
| `new Result<T, TError>(value)` | Creates a successful result. |
| `new Result<T, TError>(errorCode)` | Creates a failed result. Throws `ArgumentOutOfRangeException` if `errorCode` is the enum's default value. |
| `Result<T, TError> result = value;` | Implicit conversion from `T` to a successful result; cast syntax also works. |

> `default(Result<T, TError>)` is a successful result with `default(T)` as its value.

### Inspection and value access

| Member | Description |
| --- | --- |
| `IsSuccessful` | `true` when the result holds a value. |
| `Error` | The error code (the enum's default value on success). |
| `Value` | Returns the value; throws `UndefinedResultException<TError>` on failure. |
| `ValueRef` | `ref readonly` access to the value; throws `UndefinedResultException<TError>` on failure. |
| `ValueOrDefault` | Returns the value or `default(T)` without throwing. |
| `TryGet(out T result)` | Returns `true` and the value on success; otherwise `false` with `default(T)`. |

### Fallbacks and transformations

| Member | Description |
| --- | --- |
| `Or(T defaultValue)` | Returns the value on success, otherwise `defaultValue`. |
| `OrInvoke(Func<T>)` | Returns the value on success, otherwise invokes the delegate. |
| `OrInvoke(Func<TError, T>)` | Same, passing the error code to the delegate. |
| `OrInvoke(delegate*<T>)` / `OrInvoke(delegate*<TError, T>)` | Function pointer overloads that avoid delegate allocation. |
| `OrThrow(Func<TError, Exception>)` | Returns the value on success, otherwise throws the produced exception. |
| `OrThrow(delegate*<TError, Exception>)` | Function pointer overload of `OrThrow`. |
| `Convert<TResult>(Converter<T, TResult>)` | Maps the success value to an unmanaged `TResult`; forwards the error on failure. |
| `Convert<TResult>(Converter<T, Result<TResult, TError>>)` | Maps to another result; short-circuits on failure. |
| Function pointer `Convert` overloads | Allocation-free mapping equivalents; `TResult` must be unmanaged. |
| `ToString()` | Returns the value's string on success, otherwise the error code's name. |

### Operators

| Operator | Description |
| --- | --- |
| `(T)result` | Explicit conversion to `T`; throws `UndefinedResultException<TError>` on failure. |
| `result \| defaultValue` | Returns the value on success, otherwise `defaultValue`. |
| `first \| second` | Returns `first` if successful, otherwise `second`. |
| `left & right` | `true` when both results are successful. |
| `!result` | `true` when the result is a failure. |
| `if (result)` | Uses the `true`/`false` operators; succeeds when `IsSuccessful`. |

## Design notes

- **Values must be unmanaged.** `T : unmanaged` accepts primitives, enums, tuples of unmanaged types, and structs whose fields are all unmanaged — including nested `Result<T, TError>`. Reference types, nullable value types such as `int?`, and structs with reference fields are rejected at compile time.
- **Error enums must reserve zero for success.** `RuntimeHelpers.IsDefault` determines success, so an error enum member with value `0` represents a successful result and cannot be used to construct a failure.
- **Failure construction is explicit.** Passing the default error code to the constructor throws `ArgumentOutOfRangeException`.
- **Unsafe internals are contained.** `Result<T, TError>` uses `Unsafe.SkipInit` for failure values and `System.Runtime.Intrinsics.Vector`-based helpers internally to avoid boxing and unnecessary work.

## Requirements

- .NET 11.0 SDK/runtime (the package targets `net11.0`)
- The success value type `T` and conversion result `TResult` must be unmanaged types
- Consuming the `delegate*` (function pointer) overloads requires `AllowUnsafeBlocks` in the consuming project

## Building and testing

```bash
# Restore, build, and test
dotnet build
dotnet test

# Release build and package
dotnet build -c Release
dotnet pack src/UnmanagedResult.csproj -c Release --output ./artifacts
```

CI runs the test suite on Windows, Linux, and macOS. Pushing a bump to `<Version>` in `src/UnmanagedResult.csproj` to `main` publishes the package to NuGet and GitHub Packages and creates the matching `v<Version>` tag and GitHub Release.

## License

Licensed under the [MIT License](LICENSE).
