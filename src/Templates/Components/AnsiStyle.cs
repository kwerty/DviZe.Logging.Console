namespace Kwerty.DviZe.Logging.Console.Templates.Components;

/// <summary>
/// A component that sets an ANSI style.
/// </summary>
public class AnsiStyle(DviZeConsoleStyle initial = default) : DviZeConsoleTemplate, IStyleComponent
{
    protected DviZeConsoleStyle style;

    public override void Reset(DviZeConsoleOptions options)
    {
        base.Reset(options);
        style = initial;
    }

    DviZeConsoleColor IStyleComponent.ForegroundColor
    {
        set => style = style with { ForegroundColor = value };
    }

    DviZeConsoleColor IStyleComponent.BackgroundColor
    {
        set => style = style with { BackgroundColor = value };
    }

    bool IStyleComponent.ExtendBackgroundColorToEndOfLine
    {
        set => style = style with { ExtendBackgroundColorToEndOfLine = value };
    }

    bool IStyleComponent.SwapForegroundAndBackgroundColors
    {
        set => style = style with { SwapForegroundAndBackgroundColors = value };
    }

    bool IStyleComponent.BoldOrIntense
    {
        set => style = style with { BoldOrIntense = value };
    }

    bool IStyleComponent.Dim
    {
        set => style = style with { Dim = value };
    }

    bool IStyleComponent.Italic
    {
        set => style = style with { Italic = value };
    }

    DviZeConsoleUnderlineStyle IStyleComponent.UnderlineStyle
    {
        set => style = style with { UnderlineStyle = value };
    }

    DviZeConsoleColor IStyleComponent.UnderlineColor
    {
        set => style = style with { UnderlineColor = value };
    }

    bool IStyleComponent.Strikethrough
    {
        set => style = style with { Strikethrough = value };
    }

    bool IStyleComponent.Overline
    {
        set => style = style with { Overline = value };
    }

    bool IStyleComponent.Blink
    {
        set => style = style with { Blink = value };
    }

    bool IStyleComponent.Hidden
    {
        set => style = style with { Hidden = value };
    }

    public virtual DviZeConsoleStyle GetEffectiveStyle<TState>(in DviZeConsoleLogEntry<TState> logEntry) => style;

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        var effectiveStyle = GetEffectiveStyle(in logEntry);
        writer.SetStyle(in effectiveStyle);
    }
}
