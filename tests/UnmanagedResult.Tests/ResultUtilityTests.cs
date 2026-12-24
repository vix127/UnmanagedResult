using System;
using Xunit;
using UnmanagedResult;

namespace UnmanagedResult.Tests;

public class ResultUtilityTests
{
    [Fact]
    public void ToString_SuccessfulResultWithValue_ReturnsValueToString()
    {
        var result = new Result<int, TestError>(42);

        Assert.Equal("42", result.ToString());
    }

    [Fact]
    public void ToString_SuccessfulResultWithUnmanagedStruct_ReturnsStructToString()
    {
        var result = new Result<TestPoint, TestError>(new TestPoint { X = 1, Y = 2 });

        Assert.Equal("(1, 2)", result.ToString());
    }

    [Fact]
    public void ToString_FailedResult_ReturnsErrorCodeToString()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        Assert.Equal("NotFound", result.ToString());
    }

    [Fact]
    public void ToString_FailedResultWithDifferentError_ReturnsErrorCodeToString()
    {
        var result = new Result<int, TestError>(TestError.InvalidInput);

        Assert.Equal("InvalidInput", result.ToString());
    }
}
