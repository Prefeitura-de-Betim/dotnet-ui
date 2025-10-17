// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;

namespace DotnetUI.Utilities;

/// <summary>
/// Provides functionality to generate unique identifiers using Base32 encoding.
/// </summary>
[ExcludeFromCodeCoverage]
internal static class Identifier
{
    // Base32 encoding - in ASCII sort order for easy text-based sorting
    private static readonly char[] s_encode32Chars = "0123456789abcdefghijklmnopqrstuvxyz".ToCharArray();

    // Seed the ID for this application instance with the number of 100-nanosecond intervals
    // that have elapsed since 12:00:00 midnight, January 1, 0001, for a roughly increasing _lastId over restarts
    private static long s_lastId = DateTime.Now.Ticks;

    /// <summary>
    /// Generates a Base32-encoded identifier string of the specified length.
    /// </summary>
    /// <param name="id">The numeric value to encode.</param>
    /// <param name="length">The desired length of the resulting identifier string.</param>
    /// <returns>A Base32-encoded string representation of the given numeric value.</returns>
    private static string Generate(long id, int length)
    {
        return string.Create(length, id, (buffer, value) =>
        {
            var encode32Chars = s_encode32Chars;

            for (var i = length - 1; i >= 0; i--)
            {
                buffer[i] = encode32Chars[value & 31];
                value >>= 5;
            }
        });
    }

    /// <summary>
    /// Generates a new unique identifier string.
    /// </summary>
    /// <param name="length">The desired length of the identifier string. Default is 8.</param>
    /// <returns>A new unique Base32-encoded identifier string.</returns>
    public static string New(int length = 8)
    {
        return Generate(Interlocked.Increment(ref s_lastId), length);
    }
}
