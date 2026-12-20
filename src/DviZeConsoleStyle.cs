using System;

namespace Kwerty.DviZe.Logging.Console;

public readonly record struct DviZeConsoleStyle
{
    public DviZeConsoleColor? ForegroundColor { get; init; }

    public DviZeConsoleColor? BackgroundColor { get; init; }

    /// <summary>
    /// Whether the background extends to the end of the line.
    /// </summary>
    public bool? ExtendBackgroundColorToEndOfLine { get; init; }

    public bool? SwapForegroundAndBackgroundColors { get; init; }

    public bool? BoldOrIntense { get; init; }

    public bool? Dim { get; init; }

    public bool? Italic { get; init; }

    public DviZeConsoleUnderlineStyle? UnderlineStyle { get; init; }

    public DviZeConsoleColor? UnderlineColor { get; init; }

    public bool? Strikethrough { get; init; }

    public bool? Overline { get; init; }

    public bool? Blink { get; init; }

    public bool? Hidden { get; init; }

    public static DviZeConsoleStyle Composite(params ReadOnlySpan<DviZeConsoleStyle> styles)
    {
        var composite = new DviZeConsoleStyle();

        foreach (var style in styles)
        {
            composite = new DviZeConsoleStyle
            {
                ForegroundColor = style.ForegroundColor ?? composite.ForegroundColor,
                BackgroundColor = style.BackgroundColor ?? composite.BackgroundColor,
                ExtendBackgroundColorToEndOfLine = style.ExtendBackgroundColorToEndOfLine ?? composite.ExtendBackgroundColorToEndOfLine,
                SwapForegroundAndBackgroundColors = style.SwapForegroundAndBackgroundColors ?? composite.SwapForegroundAndBackgroundColors,
                BoldOrIntense = style.BoldOrIntense ?? composite.BoldOrIntense,
                Dim = style.Dim ?? composite.Dim,
                Italic = style.Italic ?? composite.Italic,
                UnderlineStyle = style.UnderlineStyle ?? composite.UnderlineStyle,
                UnderlineColor = style.UnderlineColor ?? composite.UnderlineColor,
                Strikethrough = style.Strikethrough ?? composite.Strikethrough,
                Overline = style.Overline ?? composite.Overline,
                Blink = style.Blink ?? composite.Blink,
                Hidden = style.Hidden ?? composite.Hidden,
            };
        }

        return composite;
    }
}
