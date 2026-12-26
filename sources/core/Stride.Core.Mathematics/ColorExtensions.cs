// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Globalization;

namespace Stride.Core.Mathematics;

/// <summary>
/// A class containing extension methods for processing colors.
/// </summary>
public static class ColorExtensions
{
    /// <summary>
    /// Indicates whether the given string starts with '#'. Only the leading character is checked; the length and the hex digits are not validated.
    /// </summary>
    /// <param name="stringColor">The string to convert.</param>
    /// <returns>true if the string is not null and starts with '#'; otherwise false.</returns>
    public static bool CanConvertStringToRgba(string? stringColor)
    {
        return stringColor?.StartsWith('#') ?? false;
    }

    /// <summary>
    /// Converts a hex color string to a packed integer in the <see cref="Color(uint)"/> layout (R in the least significant byte, hex literal order 0xAABBGGRR), so <c>new Color(StringToRgba(s))</c> gives the color the string names.
    /// </summary>
    /// <param name="stringColor">The string to convert.</param>
    /// <remarks>
    /// Accepted forms: #RGB, #RRGGBB and #AARRGGBB (each digit hexadecimal). Alpha is FF when the string has no alpha digits. Example: "#FF119900" returns 0xFF009911 (A=FF, R=11, G=99, B=00). A null string, a string without a leading '#', or a length other than 4, 7 or 9 returns 0xFF000000 (opaque black). A string of length 4, 7 or 9 that contains a non-hex digit returns 0 (transparent black).
    /// </remarks>
    /// <returns>The packed color in 0xAABBGGRR order.</returns>
    public static uint StringToRgba(string? stringColor)
    {
        var intValue = 0xFF000000;
        if (stringColor?.StartsWith('#') == true)
        {
            if (stringColor.Length == "#000".Length && uint.TryParse(stringColor.AsSpan(1, 3), NumberStyles.HexNumber, null, out intValue))
            {
                intValue = ((intValue & 0x00F) << 16)
                           | ((intValue & 0x00F) << 20)
                           | ((intValue & 0x0F0) << 4)
                           | ((intValue & 0x0F0) << 8)
                           | ((intValue & 0xF00) >> 4)
                           | ((intValue & 0xF00) >> 8)
                           | 0xFF000000;
            }
            if (stringColor.Length == "#000000".Length && uint.TryParse(stringColor.AsSpan(1, 6), NumberStyles.HexNumber, null, out intValue))
            {
                intValue = ((intValue & 0x000000FF) << 16)
                           | (intValue & 0x0000FF00)
                           | ((intValue & 0x00FF0000) >> 16)
                           | 0xFF000000;
            }
            if (stringColor.Length == "#00000000".Length && uint.TryParse(stringColor.AsSpan(1, 8), NumberStyles.HexNumber, null, out intValue))
            {
                intValue = ((intValue & 0x000000FF) << 16)
                           | (intValue & 0x0000FF00)
                           | ((intValue & 0x00FF0000) >> 16)
                           | (intValue & 0xFF000000);
            }
        }
        return intValue;
    }

    /// <summary>
    /// Converts a packed color in the <see cref="Color(uint)"/> layout (0xAABBGGRR) to a "#RRGGBB" string. The alpha byte is ignored.
    /// </summary>
    /// <param name="value">The packed color, R in the least significant byte.</param>
    /// <returns>The string in #RRGGBB order.</returns>
    public static string RgbToString(int value)
    {
        var r = (value & 0x000000FF);
        var g = (value & 0x0000FF00) >> 8;
        var b = (value & 0x00FF0000) >> 16;
        return $"#{r:X2}{g:X2}{b:X2}";
    }

    /// <summary>
    /// Converts a packed color in the <see cref="Color(uint)"/> layout (0xAABBGGRR) to a "#AARRGGBB" string.
    /// </summary>
    /// <param name="value">The packed color, R in the least significant byte and A in the most significant byte.</param>
    /// <returns>The string in #AARRGGBB order, for example "#FFFF0000" for 0xFF0000FF.</returns>
    public static string RgbaToString(int value)
    {
        var r = (value & 0x000000FF);
        var g = (value & 0x0000FF00) >> 8;
        var b = (value & 0x00FF0000) >> 16;
        var a = (value & 0xFF000000) >> 24;
        return $"#{a:X2}{r:X2}{g:X2}{b:X2}";
    }
}
