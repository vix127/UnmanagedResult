using System;
using Xunit;
using UnmanagedResult;

namespace UnmanagedResult.Tests;

public unsafe class ResultTransformationTests
{
    [Fact]
    public void Or_SuccessfulResult_ReturnsValue()
    {
        var result = new Result<int, TestError>(42);

        Assert.Equal(42, result.Or(100));
    }

    [Fact]
    public void Or_FailedResult_ReturnsDefaultValue()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        Assert.Equal(100, result.Or(100));
    }

    [Fact]
    public void Or_WithReferenceType_FailedResult_ReturnsProvidedDefault()
    {
        var defaultObj = new object();
        var result = new Result<object, TestError>(TestError.NotFound);

        Assert.Same(defaultObj, result.Or(defaultObj));
    }

    [Fact]
    public void OrInvoke_Func_SuccessfulResult_ReturnsValue()
    {
        var result = new Result<int, TestError>(42);

        Assert.Equal(42, result.OrInvoke(() => 100));
    }

    [Fact]
    public void OrInvoke_Func_FailedResult_InvokesDelegateAndReturnsResult()
    {
        var result = new Result<int, TestError>(TestError.NotFound);
        var invoked = false;

        var value = result.OrInvoke(() => { invoked = true; return 100; });

        Assert.True(invoked);
        Assert.Equal(100, value);
    }

    [Fact]
    public void OrInvoke_FuncPtr_SuccessfulResult_ReturnsValue()
    {
        var result = new Result<int, TestError>(42);

        Assert.Equal(42, result.OrInvoke(&DefaultValue));
    }

    [Fact]
    public void OrInvoke_FuncPtr_FailedResult_InvokesDelegateAndReturnsResult()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var value = result.OrInvoke(&DefaultValue);

        Assert.Equal(100, value);
    }

    [Fact]
    public void OrInvoke_FuncWithError_SuccessfulResult_ReturnsValue()
    {
        var result = new Result<int, TestError>(42);

        Assert.Equal(42, result.OrInvoke(err => 100));
    }

    [Fact]
    public void OrInvoke_FuncWithError_FailedResult_InvokesDelegateWithError()
    {
        var result = new Result<int, TestError>(TestError.NotFound);
        TestError? capturedError = null;

        var value = result.OrInvoke(err => { capturedError = err; return 100; });

        Assert.Equal(TestError.NotFound, capturedError);
        Assert.Equal(100, value);
    }

    [Fact]
    public void OrInvoke_FuncPtrWithError_SuccessfulResult_ReturnsValue()
    {
        var result = new Result<int, TestError>(42);

        Assert.Equal(42, result.OrInvoke(&DefaultValueWithError));
    }

    [Fact]
    public void OrInvoke_FuncPtrWithError_FailedResult_InvokesDelegateWithError()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var value = result.OrInvoke(&DefaultValueWithError);

        Assert.Equal(100, value);
    }

    [Fact]
    public void OrThrow_SuccessfulResult_ReturnsValue()
    {
        var result = new Result<int, TestError>(42);

        Assert.Equal(42, result.OrThrow(err => new Exception("fail")));
    }

    [Fact]
    public void OrThrow_FailedResult_ThrowsExceptionFromFactory()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var ex = Assert.Throws<InvalidOperationException>(() => result.OrThrow(err => new InvalidOperationException($"Error: {err}")));
        Assert.Contains("NotFound", ex.Message);
    }

    [Fact]
    public void OrThrow_FuncPtr_SuccessfulResult_ReturnsValue()
    {
        var result = new Result<int, TestError>(42);

        Assert.Equal(42, result.OrThrow(&ThrowException));
    }

    [Fact]
    public void OrThrow_FuncPtr_FailedResult_ThrowsExceptionFromFactory()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var ex = Assert.Throws<InvalidOperationException>(() => result.OrThrow(&ThrowInvalidOperationException));
        Assert.Contains("NotFound", ex.Message);
    }

    [Fact]
    public void Convert_Converter_SuccessfulResult_ReturnsConvertedValue()
    {
        var result = new Result<int, TestError>(42);

        var converted = result.Convert(x => x.ToString());

        Assert.True(converted.IsSuccessful);
        Assert.Equal("42", converted.Value);
    }

    [Fact]
    public void Convert_Converter_FailedResult_ForwardsError()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var converted = result.Convert(x => x.ToString());

        Assert.False(converted.IsSuccessful);
        Assert.Equal(TestError.NotFound, converted.Error);
    }

    [Fact]
    public void Convert_ConverterToResult_SuccessfulResult_ReturnsConvertedResult()
    {
        var result = new Result<int, TestError>(42);

        var converted = result.Convert(x => new Result<string, TestError>(x.ToString()));

        Assert.True(converted.IsSuccessful);
        Assert.Equal("42", converted.Value);
    }

    [Fact]
    public void Convert_ConverterToResult_SuccessfulResultWithFailedConversion_ForwardsError()
    {
        var result = new Result<int, TestError>(42);

        var converted = result.Convert(x => new Result<string, TestError>(TestError.InvalidInput));

        Assert.False(converted.IsSuccessful);
        Assert.Equal(TestError.InvalidInput, converted.Error);
    }

    [Fact]
    public void Convert_ConverterToResult_FailedResult_ForwardsError()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var converted = result.Convert(x => new Result<string, TestError>(x.ToString()));

        Assert.False(converted.IsSuccessful);
        Assert.Equal(TestError.NotFound, converted.Error);
    }

    [Fact]
    public void Convert_FuncPtr_SuccessfulResult_ReturnsConvertedValue()
    {
        var result = new Result<int, TestError>(42);

        var converted = result.Convert((delegate*<int, string>)&IntToString);

        Assert.True(converted.IsSuccessful);
        Assert.Equal("42", converted.Value);
    }

    [Fact]
    public void Convert_FuncPtr_FailedResult_ForwardsError()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var converted = result.Convert((delegate*<int, string>)&IntToString);

        Assert.False(converted.IsSuccessful);
        Assert.Equal(TestError.NotFound, converted.Error);
    }

    // Note: The flat function pointer overload (delegate*<T, TResult>) and the
    // Result-returning function pointer overload (delegate*<T, Result<TResult, TError>>)
    // are ambiguous when TResult = Result<_, _>. We test them with non-Result TResult.

    [Fact]
    public void Convert_FlatFuncPtr_SuccessfulResult_ReturnsConvertedValue()
    {
        var result = new Result<int, TestError>(42);

        var converted = result.Convert((delegate*<int, int>)&IntToInt);

        Assert.True(converted.IsSuccessful);
        Assert.Equal(42, converted.Value);
    }

    [Fact]
    public void Convert_FlatFuncPtr_FailedResult_ForwardsError()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var converted = result.Convert((delegate*<int, int>)&IntToInt);

        Assert.False(converted.IsSuccessful);
        Assert.Equal(TestError.NotFound, converted.Error);
    }

    [Fact]
    public void Convert_NestedFuncPtr_SuccessfulResult_ReturnsConvertedResult()
    {
        var result = new Result<int, TestError>(42);

        // Explicitly specify TResult to avoid ambiguity
        var converted = result.Convert<string>((delegate*<int, Result<string, TestError>>)&IntToResultString);

        Assert.True(converted.IsSuccessful);
        Assert.Equal("42", converted.Value);
    }

    [Fact]
    public void Convert_NestedFuncPtr_SuccessfulResultWithFailedConversion_ForwardsError()
    {
        var result = new Result<int, TestError>(42);

        var converted = result.Convert<string>((delegate*<int, Result<string, TestError>>)&IntToFailedResultString);

        Assert.False(converted.IsSuccessful);
        Assert.Equal(TestError.InvalidInput, converted.Error);
    }

    [Fact]
    public void Convert_NestedFuncPtr_FailedResult_ForwardsError()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var converted = result.Convert<string>((delegate*<int, Result<string, TestError>>)&IntToResultString);

        Assert.False(converted.IsSuccessful);
        Assert.Equal(TestError.NotFound, converted.Error);
    }

    private static int DefaultValue() => 100;
    private static int DefaultValueWithError(TestError error) => 100;

    private static Exception ThrowException(TestError error) => new Exception($"Error: {error}");
    private static InvalidOperationException ThrowInvalidOperationException(TestError error) => new InvalidOperationException($"Error: {error}");

    private static string IntToString(int value) => value.ToString();
    private static Result<string, TestError> IntToResultString(int value) => new(value.ToString());
    private static Result<string, TestError> IntToFailedResultString(int value) => new(TestError.InvalidInput);
    private static int IntToInt(int value) => value;
}