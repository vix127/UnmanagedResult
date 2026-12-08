// Copyright (c) 2026 Viktor Stojanović. All rights reserved.
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

using System.Numerics;
using System.Runtime.CompilerServices;

namespace UnmanagedResult;

static class AdvancedHelpers
{
    internal static ref TTo InToRef<TFrom, TTo>(ref readonly TFrom source)
            where TFrom : allows ref struct
            where TTo : allows ref struct
            => ref Unsafe.As<TFrom, TTo>(ref Unsafe.AsRef(in source));

    internal static unsafe bool IsZero(ref readonly byte address, nuint length)
    {
        var result = false;

        if (Vector.IsHardwareAccelerated && Vector<byte>.Count > sizeof(nuint))
        {
            while (length >= (nuint)Vector<byte>.Count)
            {
                if (Vector.LoadUnsafe(in address) == Vector<byte>.Zero)
                    address = ref address.Advance<Vector<byte>>(ref length);
                else
                    goto exit;
            }
        }

        while (length >= (nuint)sizeof(nuint))
        {
            if (Unsafe.ReadUnaligned<nuint>(in address) is 0U)
                address = ref address.Advance<nuint>(ref length);
            else
                goto exit;
        }

        while (length is > 0)
        {
            if (address is 0)
                address = ref address.Advance<byte>(ref length);
            else
                goto exit;
        }

        result = true;
    exit:
        return result;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static unsafe ref readonly byte Advance<T>(this ref readonly byte address, scoped ref nuint length)
    where T : unmanaged, allows ref struct
    {
        nuint size = (uint)sizeof(T);
        length -= size;
        return ref Unsafe.Add(ref Unsafe.AsRef(in address), size);
    }

    /// <summary>
    /// Extends <see cref="RuntimeHelpers"/>
    /// </summary>
    extension(RuntimeHelpers)
    {
        /// <summary>
        /// Indicates that specified value type is the default value.
        /// </summary>
        /// <typeparam name="T">The type of the value to check.</typeparam>
        /// <param name="value">Value to check.</param>
        /// <returns><see langword="true"/>, if value is default value; otherwise, <see langword="false"/>.</returns>
        public static bool IsDefault<T>(in T value)
            where T : allows ref struct
            => Unsafe.SizeOf<T>() switch
            {
                0 => true,
                sizeof(byte) => InToRef<T, byte>(in value) is 0,
                sizeof(ushort) => Unsafe.ReadUnaligned<ushort>(in InToRef<T, byte>(in value)) is 0,
                sizeof(uint) => Unsafe.ReadUnaligned<uint>(in InToRef<T, byte>(in value)) is 0U,
                sizeof(ulong) => Unsafe.ReadUnaligned<ulong>(in InToRef<T, byte>(in value)) is 0UL,
                _ => IsZero(in InToRef<T, byte>(in value), (nuint)Unsafe.SizeOf<T>()),
            };
    }
}