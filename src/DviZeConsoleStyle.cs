namespace Kwerty.DviZe.Logging.Console;

public readonly record struct DviZeConsoleStyle
{
    public DviZeConsoleColor? ForegroundColor { get; init; }

    public DviZeConsoleColor? BackgroundColor { get; init; }

    /// <summary>
    /// Whether the background extends to the end of the line.
    /// </summary>
    /// <remarks>When set, this property takes precedence over <see cref="DviZeConsoleOptions.ExtendBackgroundColorToEndOfLine"/>.</remarks>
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

    public static DviZeConsoleStyle Merge(DviZeConsoleStyle style1, DviZeConsoleStyle style2)
    {
        return new DviZeConsoleStyle
        {
            ForegroundColor = style2.ForegroundColor ?? style1.ForegroundColor,
            BackgroundColor = style2.BackgroundColor ?? style1.BackgroundColor,
            ExtendBackgroundColorToEndOfLine = style2.ExtendBackgroundColorToEndOfLine ?? style1.ExtendBackgroundColorToEndOfLine,
            SwapForegroundAndBackgroundColors = style2.SwapForegroundAndBackgroundColors ?? style1.SwapForegroundAndBackgroundColors,
            BoldOrIntense = style2.BoldOrIntense ?? style1.BoldOrIntense,
            Dim = style2.Dim ?? style1.Dim,
            Italic = style2.Italic ?? style1.Italic,
            UnderlineStyle = style2.UnderlineStyle ?? style1.UnderlineStyle,
            UnderlineColor = style2.UnderlineColor ?? style1.UnderlineColor,
            Strikethrough = style2.Strikethrough ?? style1.Strikethrough,
            Overline = style2.Overline ?? style1.Overline,
            Blink = style2.Blink ?? style1.Blink,
            Hidden = style2.Hidden ?? style1.Hidden,
        };
    }
}
