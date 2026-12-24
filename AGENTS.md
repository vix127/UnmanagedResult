## Project Overview

**UnmanagedResult** is a .NET library providing `IResult<T, TError>`, allocation-free `Result<T, TError>`, and `Error` types for high-performance error handling without managed heap allocations. The library targets .NET 11.0 and uses C# 15.0 with unsafe code enabled.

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

## Branching and commits

- Never commit or push directly to the remote `main` branch.
- Always work on a separate branch and open a pull request.
- Name branches by the kind of change, for example:
  - `feature/<name>` for new features
  - `docs/<name>` for documentation
  - `fix/<name>` for bug fixes
  - `test/<name>` for test-only changes
  - `refactor/<name>` for refactors

## Versioning

Version set in `src/UnmanagedResult.csproj`: `<Version>0.4.0</Version>` — bump it before merging to `main` to publish a new version and create the matching `v<Version>` tag and GitHub Release. If the version already exists on nuget.org, the publish/release steps are skipped.
