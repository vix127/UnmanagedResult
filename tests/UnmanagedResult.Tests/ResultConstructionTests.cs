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
    public void SuccessConstructor_WithReferenceType_CreatesSuccessfulResult()
    {
        var obj = new object();
        var result = new Result<object, TestError>(obj);

        Assert.True(result.IsSuccessful);
        Assert.Same(obj, result.Value);
    }

    [Fact]
    public void SuccessConstructor_WithNullValue_CreatesSuccessfulResult()
    {
        var result = new Result<string, TestError>(null!);

        Assert.True(result.IsSuccessful);
        Assert.Null(result.Value);
    }

    [Fact]
    public void SuccessConstructor_WithNullableValueType_CreatesSuccessfulResult()
    {
        int? value = 100;
        var result = new Result<int?, TestError>(value);

        Assert.True(result.IsSuccessful);
        Assert.Equal(100, result.Value);
    }

    [Fact]
    public void SuccessConstructor_WithNullNullableValueType_CreatesSuccessfulResult()
    {
        int? value = null;
        var result = new Result<int?, TestError>(value);

        Assert.True(result.IsSuccessful);
        Assert.Null(result.Value);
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