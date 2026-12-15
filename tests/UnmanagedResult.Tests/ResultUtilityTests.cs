using System;
using Xunit;
using UnmanagedResult;

namespace UnmanagedResult.Tests;

public class ResultUtilityTests
{
    [Fact]
    public void Box_SuccessfulResult_ReturnsBoxedSuccess()
    {
        var result = new Result<int, TestError>(42);

        var boxed = result.Box();

        Assert.True(boxed.IsSuccessful);
        Assert.Equal(42, boxed.Value);
        Assert.IsType<int>(boxed.Value);
    }

    [Fact]
    public void Box_FailedResult_ReturnsBoxedFailure()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var boxed = result.Box();

        Assert.False(boxed.IsSuccessful);
        Assert.Equal(TestError.NotFound, boxed.Error);
    }

    [Fact]
    public void Box_WithReferenceType_SuccessfulResult_ReturnsSameReference()
    {
        var obj = new object();
        var result = new Result<object, TestError>(obj);

        var boxed = result.Box();

        Assert.True(boxed.IsSuccessful);
        Assert.Same(obj, boxed.Value);
    }

    [Fact]
    public void Box_WithNullReference_SuccessfulResult_ReturnsNull()
    {
        var result = new Result<string, TestError>(null!);

        var boxed = result.Box();

        Assert.True(boxed.IsSuccessful);
        Assert.Null(boxed.Value);
    }

    [Fact]
    public void ToString_SuccessfulResultWithValue_ReturnsValueToString()
    {
        var result = new Result<int, TestError>(42);

        Assert.Equal("42", result.ToString());
    }

    [Fact]
    public void ToString_SuccessfulResultWithNull_ReturnsNull()
    {
        var result = new Result<string, TestError>(null!);

        Assert.Null(result.ToString());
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