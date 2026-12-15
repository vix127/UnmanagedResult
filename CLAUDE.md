# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**UnmanagedResult** is a .NET library providing allocation-free `Result<T, TError>` and `Error` types for high-performance error handling without managed heap allocations. The library targets .NET 11.0 and uses C# 15.0 with unsafe code enabled.

## Architecture

### Core Type: `Result<T, TError>`

A readonly struct (`struct Result<T, TError>`) where:
- `T` — the success value type (any type, no constraints)
- `TError` — an `unmanaged` enum representing error codes (must have default value = success)

Key design decisions:
- **Zero allocations** — uses `Unsafe.SkipInit` for error cases, no boxing
- **Unsafe/ref-based internals** — `AdvancedHelpers.IsDefault<T>` uses `Unsafe` and `Vector` intrinsics to check default values without boxing
- **Error code constraint** — `TError : unmanaged, Enum` ensures stack-only error representation
- **Default error = success** — `RuntimeHelpers.IsDefault(in errorCode)` determines success

### Supporting Types

- **`AdvancedHelpers`** — internal unsafe utilities:
  - `IsDefault<T>` — checks if a value is default using size-based branching and vectorized comparison
  - `IsZero` — vectorized zero-check for larger types
  - `InToRef` — type-punning via `Unsafe.As`
- **`UndefinedResultException<TError>`** — thrown when accessing `Value`/`ValueRef` on failed results

### Public API Surface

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
- `Box()` → `Result<object?, TError>` for boxing when needed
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
├── Result.cs              # Main Result<T, TError> type
├── AdvancedHelpers.cs     # Unsafe internals (IsDefault, vectorized zero-check)
├── UndefinedResultException.cs  # Exception for failed value access
└── UnmanagedResult.csproj # Project targeting net11.0, LangVersion 15.0

tests/
└── UnmanagedResult.Tests/
    ├── UnmanagedResult.Tests.csproj  # xUnit test project, net11.0, unsafe
    ├── TestFixtures.cs               # Shared test enums (TestError, TestErrorLarge)
    ├── ResultConstructionTests.cs    # Construction (success/failure/default error)
    ├── ResultValueAccessTests.cs     # Value, ValueRef, ValueOrDefault, TryGet
    ├── ResultTransformationTests.cs  # Or, OrInvoke, OrThrow, Convert (all overloads)
    ├── ResultOperatorTests.cs        # Implicit, explicit, |, &, !, true, false
    ├── ResultUtilityTests.cs         # Box, ToString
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
- **Throw expressions**: disallowed
- **System directives**: sorted first

## Key Implementation Details

### Default Value Checking (`AdvancedHelpers.IsDefault`)

Uses size-based dispatch:
- Size 0 → `true`
- 1 byte → direct byte compare
- 2 bytes → `ushort` unaligned read
- 4 bytes → `uint` unaligned read
- 8 bytes → `ulong` unaligned read
- Larger → `IsZero` with vectorized `Vector<byte>` comparison when hardware accelerated, falling back to `nuint` chunked reads

## CI/CD

- **CI** (`.github/workflows/dotnet.yml`): Runs on push/PR to `main`, uses .NET 11.0.x, builds and tests on Windows, Linux, and macOS (matrix strategy)
- **CD** (`.github/workflows/publish.yml`): Triggers on published release, packs and pushes to GitHub Packages and nuget.org (temporarily disabled)

## Test Coverage

Current coverage: **~91.6% line / ~93.5% branch** (exceeds 80% minimum)

Test project: `tests/UnmanagedResult.Tests` (xUnit, 127 tests)
- All public API surface covered
- Internal `AdvancedHelpers.IsDefault` tested via `InternalsVisibleTo`
- Edge cases: nested results, large enums, function pointers, chained operations

## Versioning

Version set in `src/UnmanagedResult.csproj`: `<Version>0.1.0</Version>` — update before packing releases.

## Git Commit Convention

**Always include the Claude co-author attribution** on commits where Claude has contributed:

```
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
```

(Adjust the model name if using a different Claude variant, e.g., `Claude Sonnet 5.5`, `Claude Haiku 5.5`, `Claude Fable 5.2`)

This applies to:
- Commits implementing features, fixes, or refactoring done by Claude
- Commits adding tests, documentation, or CI changes Claude wrote
- Any commit where Claude generated or significantly modified the code

Add this line at the end of the commit message (not in the subject line).