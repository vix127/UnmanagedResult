using System;
using Xunit;
using UnmanagedResult;

namespace UnmanagedResult.Tests;

public unsafe class ResultInterfaceTests
{
    [Fact]
    public void Interface_InheritedMembers_ForwardToResult()
    {
        IResult<int, TestError> successful = new Result<int, TestError>(42);
        IResult<int, TestError> failed = new Result<int, TestError>(TestError.NotFound);

        Assert.True(successful.IsSuccessful);
        Assert.Equal(TestError.Success, successful.Error);
        Assert.Equal(42, successful.Value);
        Assert.Equal(42, successful.ValueOrDefault);
        Assert.True(successful.TryGet(out var value));
        Assert.Equal(42, value);
        Assert.Equal(42, successful.Or(100));

        Assert.False(failed.IsSuccessful);
        Assert.Equal(TestError.NotFound, failed.Error);
        Assert.Equal(default, failed.ValueOrDefault);
        Assert.False(failed.TryGet(out var failedValue));
        Assert.Equal(default, failedValue);
        Assert.Equal(100, failed.Or(100));
    }

    [Fact]
    public void Interface_Value_ThrowsOnFailure()
    {
        IResult<int, TestError> result = new Result<int, TestError>(TestError.NotFound);

        var ex = Assert.Throws<UndefinedResultException<TestError>>(() => result.Value);
        Assert.Equal(TestError.NotFound, ex.ErrorCode);
    }

    [Fact]
    public void Interface_ValueRef_ReturnsRefToValue()
    {
        IResult<int, TestError> result = new Result<int, TestError>(42);

        ref readonly var valueRef = ref result.ValueRef;
        Assert.Equal(42, valueRef);
    }

    [Fact]
    public void Interface_OrInvoke_DispatchesAllOverloads()
    {
        IResult<int, TestError> result = new Result<int, TestError>(TestError.NotFound);

        Assert.Equal(100, result.OrInvoke(() => 100));
        Assert.Equal(100, result.OrInvoke(&DefaultValue));
        Assert.Equal(100, result.OrInvoke(err => err == TestError.NotFound ? 100 : -1));
        Assert.Equal(100, result.OrInvoke(&DefaultValueWithError));
    }

    [Fact]
    public void Interface_OrThrow_DispatchesAllOverloads()
    {
        IResult<int, TestError> successful = new Result<int, TestError>(42);
        IResult<int, TestError> failed = new Result<int, TestError>(TestError.NotFound);

        Assert.Equal(42, successful.OrThrow(err => new InvalidOperationException($"Error: {err}")));
        Assert.Equal(42, successful.OrThrow(&CreateException));

        var ex = Assert.Throws<InvalidOperationException>(() => failed.OrThrow(err => new InvalidOperationException($"Error: {err}")));
        Assert.Contains("NotFound", ex.Message);

        ex = Assert.Throws<InvalidOperationException>(() => failed.OrThrow(&CreateException));
        Assert.Contains("NotFound", ex.Message);
    }

    [Fact]
    public void Interface_Convert_DispatchesAllOverloads()
    {
        IResult<int, TestError> result = new Result<int, TestError>(42);

        var converted = result.Convert(x => (long)x * 2);
        Assert.True(converted.IsSuccessful);
        Assert.Equal(84L, converted.Value);

        var convertedResult = result.Convert(x => new Result<long, TestError>((long)x * 2));
        Assert.True(convertedResult.IsSuccessful);
        Assert.Equal(84L, convertedResult.Value);

        var funcPtrConverted = result.Convert((delegate*<int, long>)&IntToLong);
        Assert.True(funcPtrConverted.IsSuccessful);
        Assert.Equal(420L, funcPtrConverted.Value);

        var funcPtrConvertedResult = result.Convert<long>((delegate*<int, Result<long, TestError>>)&IntToResultLong);
        Assert.True(funcPtrConvertedResult.IsSuccessful);
        Assert.Equal(420L, funcPtrConvertedResult.Value);
    }

    private static int DefaultValue() => 100;

    private static int DefaultValueWithError(TestError error) => 100;

    private static InvalidOperationException CreateException(TestError error) => new($"Error: {error}");

    private static long IntToLong(int value) => value * 10L;

    private static Result<long, TestError> IntToResultLong(int value) => new(value * 10L);
}
