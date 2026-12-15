using System;
using System.Runtime.CompilerServices;
using Xunit;
using UnmanagedResult;

namespace UnmanagedResult.Tests;

public class AdvancedHelpersTests
{
    [Fact]
    public void IsDefault_EmptyStruct_ReturnsTrue()
    {
        var empty = new EmptyStruct();

        Assert.True(RuntimeHelpers.IsDefault(in empty));
    }

    [Fact]
    public void IsDefault_ByteZero_ReturnsTrue()
    {
        byte value = 0;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_ByteNonZero_ReturnsFalse()
    {
        byte value = 42;

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_UShortZero_ReturnsTrue()
    {
        ushort value = 0;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_UShortNonZero_ReturnsFalse()
    {
        ushort value = 42;

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_UIntZero_ReturnsTrue()
    {
        uint value = 0;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_UIntNonZero_ReturnsFalse()
    {
        uint value = 42;

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_ULongZero_ReturnsTrue()
    {
        ulong value = 0;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_ULongNonZero_ReturnsFalse()
    {
        ulong value = 42;

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_IntZero_ReturnsTrue()
    {
        int value = 0;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_IntNonZero_ReturnsFalse()
    {
        int value = 42;

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_LongZero_ReturnsTrue()
    {
        long value = 0;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_LongNonZero_ReturnsFalse()
    {
        long value = 42;

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_FloatZero_ReturnsTrue()
    {
        float value = 0f;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_FloatNonZero_ReturnsFalse()
    {
        float value = 3.14f;

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_DoubleZero_ReturnsTrue()
    {
        double value = 0.0;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_DoubleNonZero_ReturnsFalse()
    {
        double value = 3.14;

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_BoolFalse_ReturnsTrue()
    {
        bool value = false;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_BoolTrue_ReturnsFalse()
    {
        bool value = true;

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_CharZero_ReturnsTrue()
    {
        char value = '\0';

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_CharNonZero_ReturnsFalse()
    {
        char value = 'A';

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_GuidEmpty_ReturnsTrue()
    {
        var value = Guid.Empty;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_GuidNonEmpty_ReturnsFalse()
    {
        var value = Guid.NewGuid();

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_EnumDefault_ReturnsTrue()
    {
        TestError value = TestError.Success;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_EnumNonDefault_ReturnsFalse()
    {
        TestError value = TestError.NotFound;

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_LargeStruct_AllZeros_ReturnsTrue()
    {
        var value = new LargeStruct();

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_LargeStruct_NonZero_ReturnsFalse()
    {
        var value = new LargeStruct { Field1 = 1 };

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_LargeStruct_PartialZero_ReturnsFalse()
    {
        var value = new LargeStruct { Field8 = 1 };

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_NullableIntNull_ReturnsTrue()
    {
        int? value = null;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_NullableIntHasValue_ReturnsFalse()
    {
        int? value = 42;

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_NullableStructNull_ReturnsTrue()
    {
        LargeStruct? value = null;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_NullableStructHasValue_ReturnsFalse()
    {
        LargeStruct? value = new LargeStruct();

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_ReferenceTypeNull_ReturnsTrue()
    {
        string value = null!;

        Assert.True(RuntimeHelpers.IsDefault(in value));
    }

    [Fact]
    public void IsDefault_ReferenceTypeNonNull_ReturnsFalse()
    {
        string value = "test";

        Assert.False(RuntimeHelpers.IsDefault(in value));
    }

    private struct EmptyStruct { }

    #pragma warning disable CS0649
    private struct LargeStruct
    {
        public ulong Field1;
        public ulong Field2;
        public ulong Field3;
        public ulong Field4;
        public ulong Field5;
        public ulong Field6;
        public ulong Field7;
        public ulong Field8;
    }
    #pragma warning restore CS0649
}