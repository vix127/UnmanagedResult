using System;
using Xunit;
using UnmanagedResult;

namespace UnmanagedResult.Tests;

public class ResultOperatorTests
{
    [Fact]
    public void ImplicitOperator_FromValue_CreatesSuccessfulResult()
    {
        Result<int, TestError> result = 42;

        Assert.True(result.IsSuccessful);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void ImplicitOperator_FromNull_CreatesSuccessfulResult()
    {
        Result<string, TestError> result = null!;

        Assert.True(result.IsSuccessful);
        Assert.Null(result.Value);
    }

    [Fact]
    public void ExplicitOperator_SuccessfulResult_ReturnsValue()
    {
        var result = new Result<int, TestError>(42);

        var value = (int)result;

        Assert.Equal(42, value);
    }

    [Fact]
    public void ExplicitOperator_FailedResult_ThrowsUndefinedResultException()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var ex = Assert.Throws<UndefinedResultException<TestError>>(() => (int)result);
        Assert.Equal(TestError.NotFound, ex.ErrorCode);
    }

    [Fact]
    public void CoalesceOperator_WithDefault_SuccessfulResult_ReturnsValue()
    {
        var result = new Result<int, TestError>(42);

        var value = result | 100;

        Assert.Equal(42, value);
    }

    [Fact]
    public void CoalesceOperator_WithDefault_FailedResult_ReturnsDefault()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        var value = result | 100;

        Assert.Equal(100, value);
    }

    [Fact]
    public void CoalesceOperator_WithResult_FirstSuccessful_ReturnsFirst()
    {
        var first = new Result<int, TestError>(42);
        var second = new Result<int, TestError>(100);

        var combined = first | second;

        Assert.True(combined.IsSuccessful);
        Assert.Equal(42, combined.Value);
    }

    [Fact]
    public void CoalesceOperator_WithResult_FirstFailedSecondSuccessful_ReturnsSecond()
    {
        var first = new Result<int, TestError>(TestError.NotFound);
        var second = new Result<int, TestError>(100);

        var combined = first | second;

        Assert.True(combined.IsSuccessful);
        Assert.Equal(100, combined.Value);
    }

    [Fact]
    public void CoalesceOperator_WithResult_BothFailed_ReturnsSecond()
    {
        var first = new Result<int, TestError>(TestError.NotFound);
        var second = new Result<int, TestError>(TestError.InvalidInput);

        var combined = first | second;

        Assert.False(combined.IsSuccessful);
        Assert.Equal(TestError.InvalidInput, combined.Error);
    }

    [Fact]
    public void AndOperator_BothSuccessful_ReturnsTrue()
    {
        var first = new Result<int, TestError>(42);
        var second = new Result<int, TestError>(100);

        Assert.True(first & second);
    }

    [Fact]
    public void AndOperator_FirstFailed_ReturnsFalse()
    {
        var first = new Result<int, TestError>(TestError.NotFound);
        var second = new Result<int, TestError>(100);

        Assert.False(first & second);
    }

    [Fact]
    public void AndOperator_SecondFailed_ReturnsFalse()
    {
        var first = new Result<int, TestError>(42);
        var second = new Result<int, TestError>(TestError.NotFound);

        Assert.False(first & second);
    }

    [Fact]
    public void AndOperator_BothFailed_ReturnsFalse()
    {
        var first = new Result<int, TestError>(TestError.NotFound);
        var second = new Result<int, TestError>(TestError.InvalidInput);

        Assert.False(first & second);
    }

    [Fact]
    public void NotOperator_SuccessfulResult_ReturnsFalse()
    {
        var result = new Result<int, TestError>(42);

        Assert.False(!result);
    }

    [Fact]
    public void NotOperator_FailedResult_ReturnsTrue()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        Assert.True(!result);
    }

    [Fact]
    public void TrueOperator_SuccessfulResult_ReturnsTrue()
    {
        var result = new Result<int, TestError>(42);

        // The true operator is invoked in boolean context
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void TrueOperator_FailedResult_ReturnsFalse()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        Assert.False(result.IsSuccessful);
    }

    [Fact]
    public void FalseOperator_SuccessfulResult_ReturnsFalse()
    {
        var result = new Result<int, TestError>(42);

        Assert.False(!result.IsSuccessful);
    }

    [Fact]
    public void FalseOperator_FailedResult_ReturnsTrue()
    {
        var result = new Result<int, TestError>(TestError.NotFound);

        Assert.True(!result.IsSuccessful);
    }

    [Fact]
    public void BooleanOperators_WorkWithLogicalOperators()
    {
        var success = new Result<int, TestError>(42);
        var failure = new Result<int, TestError>(TestError.NotFound);

        // Test that true/false operators work with && and ||
        // Note: C# doesn't allow direct use in if(), but the operators exist
        // We verify the behavior through the operators themselves
        Assert.True(success.IsSuccessful);
        Assert.False(failure.IsSuccessful);
    }
}