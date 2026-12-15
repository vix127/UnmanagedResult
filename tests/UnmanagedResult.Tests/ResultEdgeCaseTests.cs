using System;
using Xunit;
using UnmanagedResult;

namespace UnmanagedResult.Tests;

public unsafe class ResultEdgeCaseTests
{
    [Fact]
    public void NestedResult_SuccessfulOuterWithSuccessfulInner_Works()
    {
        var inner = new Result<int, TestError>(42);
        var outer = new Result<Result<int, TestError>, TestError>(inner);

        Assert.True(outer.IsSuccessful);
        Assert.True(outer.Value.IsSuccessful);
        Assert.Equal(42, outer.Value.Value);
    }

    [Fact]
    public void NestedResult_SuccessfulOuterWithFailedInner_Works()
    {
        var inner = new Result<int, TestError>(TestError.NotFound);
        var outer = new Result<Result<int, TestError>, TestError>(inner);

        Assert.True(outer.IsSuccessful);
        Assert.False(outer.Value.IsSuccessful);
        Assert.Equal(TestError.NotFound, outer.Value.Error);
    }

    [Fact]
    public void NestedResult_FailedOuter_Works()
    {
        var outer = new Result<Result<int, TestError>, TestError>(TestError.InvalidInput);

        Assert.False(outer.IsSuccessful);
        Assert.Equal(TestError.InvalidInput, outer.Error);
    }

    [Fact]
    public void Convert_NestedResult_Works()
    {
        var inner = new Result<int, TestError>(42);
        var outer = new Result<Result<int, TestError>, TestError>(inner);

        var converted = outer.Convert(x => x.Value.ToString());

        Assert.True(converted.IsSuccessful);
        Assert.Equal("42", converted.Value);
    }

    [Fact]
    public void OrInvoke_FuncPtr_WithCapture_Works()
    {
        var captured = 0;
        var result = new Result<int, TestError>(TestError.NotFound);

        var value = result.OrInvoke(() => { captured = 100; return captured; });

        Assert.Equal(100, value);
        Assert.Equal(100, captured);
    }

    [Fact]
    public void OrInvoke_FuncPtrWithError_WithCapture_Works()
    {
        TestError? capturedError = null;
        var result = new Result<int, TestError>(TestError.InvalidInput);

        var value = result.OrInvoke(err => { capturedError = err; return 100; });

        Assert.Equal(100, value);
        Assert.Equal(TestError.InvalidInput, capturedError);
    }

    [Fact]
    public void OrThrow_FuncPtr_ThrowsCorrectException()
    {
        var result = new Result<int, TestError>(TestError.Timeout);

        var ex = Assert.Throws<TimeoutException>(() => result.OrThrow((delegate*<TestError, TimeoutException>)&CreateTimeoutException));
        Assert.Contains("Timeout", ex.Message);
    }

    [Fact]
    public void LargeErrorEnum_Works()
    {
        var result = new Result<int, TestErrorLarge>(TestErrorLarge.Error2);

        Assert.False(result.IsSuccessful);
        Assert.Equal(TestErrorLarge.Error2, result.Error);
    }

    [Fact]
    public void LargeErrorEnum_Default_Throws()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new Result<int, TestErrorLarge>(TestErrorLarge.Success));
        Assert.Equal("errorCode", ex.ParamName);
    }

    [Fact]
    public void ValueTypeWithLargeSize_Works()
    {
        var large = new LargeValueType { Data = new byte[100] };
        var result = new Result<LargeValueType, TestError>(large);

        Assert.True(result.IsSuccessful);
        Assert.Equal(100, result.Value.Data.Length);
    }

    [Fact]
    public void ValueTypeWithLargeSize_Failed_Works()
    {
        var result = new Result<LargeValueType, TestError>(TestError.NotFound);

        Assert.False(result.IsSuccessful);
        Assert.Equal(default, result.ValueOrDefault);
    }

    [Fact]
    public void Convert_ToDifferentErrorType_NotSupported_CompilesButNotTested()
    {
        // This test documents that Convert preserves TError
        var result = new Result<int, TestError>(42);
        var converted = result.Convert(x => x * 2);

        Assert.True(converted.IsSuccessful);
        Assert.Equal(84, converted.Value);
    }

    [Fact]
    public void MultipleOperations_Chained_Work()
    {
        var result = new Result<int, TestError>(10)
            .Convert(x => x * 2)
            .Convert(x => x + 5)
            .Or(0);

        Assert.Equal(25, result);
    }

    [Fact]
    public void MultipleOperations_ChainedWithFailure_ShortCircuits()
    {
        var result = new Result<int, TestError>(TestError.NotFound)
            .Convert(x => x * 2)
            .Convert(x => x + 5)
            .Or(100);

        Assert.Equal(100, result);
    }

    [Fact]
    public void Box_PreservesErrorType()
    {
        var result = new Result<int, TestError>(TestError.InvalidInput);
        var boxed = result.Box();

        Assert.False(boxed.IsSuccessful);
        Assert.Equal(TestError.InvalidInput, boxed.Error);
    }

    [Fact]
    public void ToString_NullValueInSuccess_ReturnsNull()
    {
        var result = new Result<string, TestError>(null!);

        Assert.Null(result.ToString());
    }

    [Fact]
    public void ValueRef_AllowsRefRead()
    {
        var result = new Result<int, TestError>(42);

        ref readonly var valueRef = ref result.ValueRef;
        var copy = valueRef;

        Assert.Equal(42, copy);
    }

    private static TimeoutException CreateTimeoutException(TestError error) => new TimeoutException($"Timeout: {error}");

    private struct LargeValueType
    {
        public byte[] Data;
    }
}