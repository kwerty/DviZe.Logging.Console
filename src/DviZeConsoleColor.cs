using Kwerty.DviZe.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Kwerty.DviZe.Logging.Console;

[TypeConverter(typeof(Converter))]
public readonly record struct DviZeConsoleColor
{
    internal const string colorResetCode = "\x1B[0m"; // SGR Reset.
    internal const string backgroundFillCode = "\x1b[K"; // CSI Erase in Line.
    static readonly Dictionary<string, DviZeConsoleColor> colors;
    readonly string name;
    internal readonly string foregroundCode;
    internal readonly string backgroundCode;
    internal readonly string underlineColorCode;

    static DviZeConsoleColor()
    {
        colors = new List<DviZeConsoleColor>
        {
            Default,
            Black, DarkRed, DarkGreen, DarkYellow, DarkBlue, DarkMagenta, DarkCyan, Gray,
            DarkGray, Red, Green, Yellow, Blue, Magenta, Cyan, White,
        }.ToDictionary(c => c.ToString(), c => c, StringComparer.OrdinalIgnoreCase);
    }

    DviZeConsoleColor(string foregroundCode, string backgroundCode, string underlineColorCode, [CallerMemberName] string name = null)
    {
        this.foregroundCode = foregroundCode;
        this.backgroundCode = backgroundCode;
        this.underlineColorCode = underlineColorCode;
        this.name = name;
    }

    public override string ToString() => name ?? nameof(Default);

    /// <summary>
    /// Creates a color from its index in the 256-color palette (0 to 255).
    /// </summary>
    public static DviZeConsoleColor FromIndex(int index)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(index, 0, byte.MaxValue, nameof(index));

        var foregroundCode = $"\e[38;5;{index}m";
        var backgroundCode = $"\e[48;5;{index}m";
        var underlineColorCode = $"\e[58:5:{index}m"; // Uses colon-separated format for Windows Terminal compatibility.
        var name = index.ToString();
        return new DviZeConsoleColor(foregroundCode, backgroundCode, underlineColorCode, name);
    }

    /// <summary>
    /// Creates a color from its red, green and blue values (0 to 255 each).
    /// </summary>
    public static DviZeConsoleColor FromRgb(int red, int green, int blue)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(red, 0, byte.MaxValue, nameof(red));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(green, 0, byte.MaxValue, nameof(green));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(blue, 0, byte.MaxValue, nameof(blue));

        var foregroundCode = $"\e[38;2;{red};{green};{blue}m";
        var backgroundCode = $"\e[48;2;{red};{green};{blue}m";
        var underlineColorCode = $"\e[58:2::{red}:{green}:{blue}m"; // Uses colon-separated format for Windows Terminal compatibility.
        var name = $"#{red:X2}{green:X2}{blue:X2}";
        return new DviZeConsoleColor(foregroundCode, backgroundCode, underlineColorCode, name);
    }

    /// <summary>
    /// Parses a color's name, a palette index (eg.. "208") or an RGB value (eg.. "#FF8000").
    /// </summary>
    public static DviZeConsoleColor Parse(string str)
    {
        if (!TryParse(str, out var color))
        {
            throw new FormatException($"'{str}' is not a valid {nameof(DviZeConsoleColor)}.");
        }

        return color;
    }

    public static bool TryParse(string str, out DviZeConsoleColor color)
    {
        if (str == null)
        {
            color = default;
            return false;
        }

        if (colors.TryGetValue(str, out var namedColor))
        {
            color = namedColor;
            return true;
        }

        // AllowHexSpecifier just means the digits are read as hex.
        if (str.Length == 7
            && str[0] == '#'
            && byte.TryParse(str.AsSpan(1, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var red)
            && byte.TryParse(str.AsSpan(3, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var green)
            && byte.TryParse(str.AsSpan(5, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var blue))
        {
            color = FromRgb(red, green, blue);
            return true;
        }

        if (byte.TryParse(str, NumberStyles.None, CultureInfo.InvariantCulture, out var index))
        {
            color = FromIndex(index);
            return true;
        }

        color = default;
        return false;
    }

    /// <summary>
    /// The terminal's default color.
    /// </summary>
    public static readonly DviZeConsoleColor Default = default;

    public static readonly DviZeConsoleColor Black = new("\e[30m", "\e[40m", "\e[58:5:0m"); // Uses colon-separated format for Windows Terminal compatibility.

    public static readonly DviZeConsoleColor DarkRed = new("\e[31m", "\e[41m", "\e[58:5:1m");

    public static readonly DviZeConsoleColor DarkGreen = new("\e[32m", "\e[42m", "\e[58:5:2m");

    public static readonly DviZeConsoleColor DarkYellow = new("\e[33m", "\e[43m", "\e[58:5:3m");

    public static readonly DviZeConsoleColor DarkBlue = new("\e[34m", "\e[44m", "\e[58:5:4m");

    public static readonly DviZeConsoleColor DarkMagenta = new("\e[35m", "\e[45m", "\e[58:5:5m");

    public static readonly DviZeConsoleColor DarkCyan = new("\e[36m", "\e[46m", "\e[58:5:6m");

    public static readonly DviZeConsoleColor Gray = new("\e[37m", "\e[47m", "\e[58:5:7m");

    public static readonly DviZeConsoleColor DarkGray = new("\e[90m", "\e[100m", "\e[58:5:8m");

    public static readonly DviZeConsoleColor Red = new("\e[91m", "\e[101m", "\e[58:5:9m");

    public static readonly DviZeConsoleColor Green = new("\e[92m", "\e[102m", "\e[58:5:10m");

    public static readonly DviZeConsoleColor Yellow = new("\e[93m", "\e[103m", "\e[58:5:11m");

    public static readonly DviZeConsoleColor Blue = new("\e[94m", "\e[104m", "\e[58:5:12m");

    public static readonly DviZeConsoleColor Magenta = new("\e[95m", "\e[105m", "\e[58:5:13m");

    public static readonly DviZeConsoleColor Cyan = new("\e[96m", "\e[106m", "\e[58:5:14m");

    public static readonly DviZeConsoleColor White = new("\e[97m", "\e[107m", "\e[58:5:15m");

    sealed class Converter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            if (sourceType == typeof(string))
            {
                return true;
            }

            return base.CanConvertFrom(context, sourceType);
        }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (value is string str
                && TryParse(str, out var color))
            {
                return color;
            }

            return base.ConvertFrom(context, culture, value);
        }
    }
}
