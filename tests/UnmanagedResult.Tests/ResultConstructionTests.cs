using System;
using Xunit;
using UnmanagedResult;

namespace UnmanagedResult.Tests;

public class ResultConstructionTests
{
    [Fact]
    public void SuccessConstructor_WithValueType_CreatesSuccessfulResult()
    {
        var result = new Result<int, TestError>(42);

        Assert.True(result.IsSuccessful);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void SuccessConstructor_WithUnmanagedStruct_CreatesSuccessfulResult()
    {
        var point = new TestPoint { X = 1, Y = 2 };
        var result = new Result<TestPoint, TestError>(point);

        Assert.True(result.IsSuccessful);
        Assert.Equal(point, result.Value);
    }

    [Fact]
    public void SuccessConstructor_WithDefaultUnmanagedStruct_CreatesSuccessfulResult()
    {
        var result = new Result<TestPoint, TestError>(default(TestPoint));

        Assert.True(result.IsSuccessful);
        Assert.Equal(default(TestPoint), result.Value);
    }

    [Fact]
    public void SuccessConstructor_WithEnumValue_CreatesSuccessfulResult()
    {
        var result = new Result<DayOfWeek, TestError>(DayOfWeek.Monday);

        Assert.True(result.IsSuccessful);
        Assert.Equal(DayOfWeek.Monday, result.Value);
    }

    [Fact]
    public void ErrorConstructor_WithValidErrorCode_CreatesFailedResult()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        Assert.False(result.IsSuccessful);
        Assert.Equal(TestError.NotFound, result.Error);
    }

    [Fact]
    public void ErrorConstructor_WithDifferentErrorCodes_CreatesFailedResults()
    {
        var result1 = new Result<int, TestError>(TestError.InvalidInput);
        var result2 = new Result<int, TestError>(TestError.Timeout);

        Assert.False(result1.IsSuccessful);
        Assert.Equal(TestError.InvalidInput, result1.Error);

        Assert.False(result2.IsSuccessful);
        Assert.Equal(TestError.Timeout, result2.Error);
    }

    [Fact]
    public void ErrorConstructor_WithDefaultErrorCode_ThrowsArgumentOutOfRangeException()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new Result<int, TestError>(TestError.Success));
        Assert.Equal("errorCode", ex.ParamName);
    }

    [Fact]
    public void ErrorConstructor_WithLargeEnum_CreatesFailedResult()
    {
        var result = new Result<int, TestErrorLarge>(TestErrorLarge.Error1);

        Assert.False(result.IsSuccessful);
        Assert.Equal(TestErrorLarge.Error1, result.Error);
    }

    [Fact]
    public void ErrorConstructor_WithLargeEnumDefault_ThrowsArgumentOutOfRangeException()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new Result<int, TestErrorLarge>(TestErrorLarge.Success));
        Assert.Equal("errorCode", ex.ParamName);
    }
}
