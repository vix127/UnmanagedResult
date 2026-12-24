# UnmanagedResult — Agent Guidance

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**UnmanagedResult** is a .NET library providing `IResult<T, TError>`, allocation-free `Result<T, TError>`, and `Error` types for high-performance error handling without managed heap allocations. The library targets .NET 11.0 and uses C# 15.0 with unsafe code enabled.

## Architecture

### Core Types: `IResult<T, TError>` and `Result<T, TError>`

`IResult<T, TError>` is the public result contract, and `Result<T, TError>` is its readonly struct implementation, where:
- `T` — the success value type (`unmanaged` constraint)
- `TError` — an `unmanaged` enum representing error codes (must have default value = success)

`Result<T, TError>` implements `IResult<T, TError>` implicitly. The interface exposes all inspection, value access, fallback, and transformation members; constructors, operators, and the `ToString()` override remain on the struct. Using a `Result<T, TError>` through the interface boxes the struct.

Key design decisions:
- **Zero allocations** — uses `Unsafe.SkipInit` for error cases, no boxing
- **Unsafe/ref-based internals** — `AdvancedHelpers.IsDefault<T>` uses `Unsafe` and `Vector` intrinsics to check default values without boxing
- **Unmanaged value constraint** — `T : unmanaged` guarantees the result contains no managed references
- **Error code constraint** — `TError : unmanaged, Enum` ensures error codes are unmanaged enum values
- **Default error = success** — `RuntimeHelpers.IsDefault(in errorCode)` determines success

### Supporting Types

- **`IResult<T, TError>`** — public interface implemented by `Result<T, TError>`, exposing the inspection, value access, fallback, and transformation API
- **`AdvancedHelpers`** — internal unsafe utilities:
  - `IsDefault<T>` — checks if a value is default using size-based branching and vectorized comparison
  - `IsZero` — vectorized zero-check for larger types
  - `InToRef` — type-punning via `Unsafe.As`
- **`UndefinedResultException<TError>`** — thrown when accessing `Value`/`ValueRef` on failed results

### Public API Surface

`IResult<T, TError>` exposes all value access and transformation members below. Construction, operators, and `ToString()` remain on `Result<T, TError>`.

**Construction:**
- `Result(T value)` — success
- `Result(TError errorCode)` — failure (throws if errorCode is default)

**Value Access:**
- `Value` — throws `UndefinedResultException<TError>` on failure
- `ValueRef` — `ref readonly` access, same exception behavior
- `ValueOrDefault` — returns `default(T)` on failure (no throw)
- `TryGet(out T)` — pattern matching style

**Transformation:**
- `Or(T)` / `OrInvoke(Func<T>)` / `OrInvoke(delegate*<T>)` / `OrInvoke(Func<TError, T>)` / `OrInvoke(delegate*<TError, T>)`
- `OrThrow(Func<TError, Exception>)` / `OrThrow(delegate*<TError, Exception>)`
- `Convert<TResult>(Converter<T, TResult>)` / `Convert<TResult>(Converter<T, Result<TResult, TError>>)` / function pointer overloads

**Operators:**
- Implicit `T → Result<T, TError>`
- Explicit `Result<T, TError> → T` (throws on failure)
- `|` (coalesce with default or another result)
- `&` (both successful)
- `!` / `true` / `false` (boolean test)

**Utility:**
- `ToString()` — returns value.ToString() or errorCode.ToString()

## Build & Development Commands

```bash
# Build solution
dotnet build

# Run tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Build release
dotnet build -c Release

# Pack NuGet package
dotnet pack -c Release --output ./artifacts
```

## Project Structure

```
src/
├── IResult.cs                   # IResult<T, TError> interface
├── Result.cs                    # Main Result<T, TError> type implementing IResult<T, TError>
├── AdvancedHelpers.cs          # Unsafe internals (IsDefault, vectorized zero-check)
├── UndefinedResultException.cs # Exception for failed value access
└── UnmanagedResult.csproj      # Project targeting net11.0, LangVersion 15.0

tests/
└── UnmanagedResult.Tests/
    ├── UnmanagedResult.Tests.csproj  # xUnit test project, net11.0, unsafe
    ├── TestFixtures.cs               # Shared test enums and unmanaged struct (TestError, TestErrorLarge, TestPoint)
    ├── ResultConstructionTests.cs    # Construction (success/failure/default error)
    ├── ResultValueAccessTests.cs     # Value, ValueRef, ValueOrDefault, TryGet
    ├── ResultTransformationTests.cs  # Or, OrInvoke, OrThrow, Convert (all overloads)
    ├── ResultOperatorTests.cs        # Implicit, explicit, |, &, !, true, false
    ├── ResultUtilityTests.cs         # ToString
    ├── ResultInterfaceTests.cs       # IResult<T, TError> interface dispatch
    ├── AdvancedHelpersTests.cs       # IsDefault for all primitive types/sizes
    └── ResultEdgeCaseTests.cs        # Nested results, large enums, fn ptrs, chaining

Examples/
└── Examples.csproj        # Console app referencing the library

.github/workflows/
├── dotnet.yml             # CI: build & test on push/PR (Windows, Linux, macOS)
└── publish.yml            # CD: pack & push to NuGet on release
```

## Coding Conventions (from `.editorconfig`)

- **Indentation**: 4 spaces
- **Namespace**: file-scoped
- **Braces**: always required (even for single-line)
- **Newlines**: before `{`, `else`, `catch`, `finally`, members in initializers
- **Var**: use everywhere (`csharp_style_var_* = true:suggestion`)
- **Predefined types**: `int` over `Int32`, `int.MaxValue` over `Int32.MaxValue`
- **Fields**: `_camelCase` for private/internal
- **System directives**: sorted first

## CI/CD

- **CI** (`.github/workflows/dotnet.yml`): Runs on push/PR to `main`, uses .NET 11.0.x, builds and tests on Windows, Linux, and macOS (matrix strategy)
- **CD** (`.github/workflows/publish.yml`): Triggers on push to `main` (and `workflow_dispatch`), runs tests, packs `src/UnmanagedResult.csproj`, pushes to GitHub Packages and nuget.org, then creates tag `v<Version>` and a GitHub Release with auto-generated notes. If `<Version>` is already on nuget.org, publish and release steps are skipped.

## Test Coverage

xUnit test project: `tests/UnmanagedResult.Tests`
- All public API surface covered
- `IResult<T, TError>` interface dispatch covered by `ResultInterfaceTests`
- Internal `AdvancedHelpers.IsDefault` tested via `InternalsVisibleTo`
- Edge cases: nested results, large enums, function pointers, chained operations

## Versioning

Version set in `src/UnmanagedResult.csproj`: `<Version>0.4.0</Version>` — bump it before merging to `main` to publish a new version and create the matching `v<Version>` tag and GitHub Release. If the version already exists on nuget.org, the publish/release steps are skipped.