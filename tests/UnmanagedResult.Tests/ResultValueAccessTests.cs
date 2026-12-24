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
    public void ValueOrDefault_WithUnmanagedStruct_ReturnsValueOnSuccess()
    {
        var point = new TestPoint { X = 1, Y = 2 };
        var result = new Result<TestPoint, TestError>(point);

        Assert.Equal(point, result.ValueOrDefault);
    }

    [Fact]
    public void ValueOrDefault_WithUnmanagedStruct_ReturnsDefaultOnFailure()
    {
        var result = new Result<TestPoint, TestError>(TestError.NotFound);

        Assert.Equal(default(TestPoint), result.ValueOrDefault);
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
    public void TryGet_WithUnmanagedStruct_SuccessfulResult_ReturnsValue()
    {
        var point = new TestPoint { X = 1, Y = 2 };
        var result = new Result<TestPoint, TestError>(point);

        var success = result.TryGet(out var value);

        Assert.True(success);
        Assert.Equal(point, value);
    }

    [Fact]
    public void TryGet_WithUnmanagedStruct_FailedResult_ReturnsDefault()
    {
        var result = new Result<TestPoint, TestError>(TestError.NotFound);

        var success = result.TryGet(out var value);

        Assert.False(success);
        Assert.Equal(default(TestPoint), value);
    }
}
