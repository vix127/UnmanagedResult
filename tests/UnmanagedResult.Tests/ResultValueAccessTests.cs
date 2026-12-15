using System;
using Xunit;
using UnmanagedResult;

namespace UnmanagedResult.Tests;

public class ResultValueAccessTests
{
    [Fact]
    public void Value_SuccessfulResult_ReturnsValue()
    {
        var result = new Result<int, TestError>(42);

        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Value_FailedResult_ThrowsUndefinedResultException()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var ex = Assert.Throws<UndefinedResultException<TestError>>(() => result.Value);
        Assert.Equal(TestError.NotFound, ex.ErrorCode);
    }

    [Fact]
    public void ValueRef_SuccessfulResult_ReturnsRefToValue()
    {
        var result = new Result<int, TestError>(42);

        ref readonly var valueRef = ref result.ValueRef;
        Assert.Equal(42, valueRef);
    }

    [Fact]
    public void ValueRef_FailedResult_ThrowsUndefinedResultException()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var ex = Assert.Throws<UndefinedResultException<TestError>>(() => result.ValueRef);
        Assert.Equal(TestError.NotFound, ex.ErrorCode);
    }

    [Fact]
    public void ValueOrDefault_SuccessfulResult_ReturnsValue()
    {
        var result = new Result<int, TestError>(42);

        Assert.Equal(42, result.ValueOrDefault);
    }

    [Fact]
    public void ValueOrDefault_FailedResult_ReturnsDefault()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        Assert.Equal(default(int), result.ValueOrDefault);
    }

    [Fact]
    public void ValueOrDefault_WithReferenceType_ReturnsNullOnFailure()
    {
        var result = new Result<string, TestError>(TestError.NotFound);

        Assert.Null(result.ValueOrDefault);
    }

    [Fact]
    public void ValueOrDefault_WithNullableValueType_ReturnsNullOnFailure()
    {
        var result = new Result<int?, TestError>(TestError.NotFound);

        Assert.Null(result.ValueOrDefault);
    }

    [Fact]
    public void TryGet_SuccessfulResult_ReturnsTrueAndSetsOutput()
    {
        var result = new Result<int, TestError>(42);

        var success = result.TryGet(out var value);

        Assert.True(success);
        Assert.Equal(42, value);
    }

    [Fact]
    public void TryGet_FailedResult_ReturnsFalseAndSetsDefault()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var success = result.TryGet(out var value);

        Assert.False(success);
        Assert.Equal(default(int), value);
    }

    [Fact]
    public void TryGet_WithReferenceType_SuccessfulResult_ReturnsValue()
    {
        var obj = new object();
        var result = new Result<object, TestError>(obj);

        var success = result.TryGet(out var value);

        Assert.True(success);
        Assert.Same(obj, value);
    }

    [Fact]
    public void TryGet_WithReferenceType_FailedResult_ReturnsNull()
    {
        var result = new Result<object, TestError>(TestError.NotFound);

        var success = result.TryGet(out var value);

        Assert.False(success);
        Assert.Null(value);
    }
}