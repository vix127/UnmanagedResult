namespace UnmanagedResult.Tests;

public enum TestError : byte
{
    Success = 0,
    NotFound = 1,
    InvalidInput = 2,
    Timeout = 3,
}

public enum TestErrorLarge : ulong
{
    Success = 0,
    Error1 = 1,
    Error2 = 2,
}