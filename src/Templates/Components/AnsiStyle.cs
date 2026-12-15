using Microsoft.Extensions.Logging.Console;

namespace Kwerty.DviZe.Logging.Console.Templates.Components;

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

    bool IStyleComponent.SwapForegroundAndBackgroundColors
    {
        set => style = style with { SwapForegroundAndBackgroundColors = value };
    }

    bool IStyleComponent.Bold
    {
        set => style = style with { Bold = value };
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

    public sealed override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleTemplateWritingContext writingContext)
    {
        if (options.EffectiveColorBehavior == LoggerColorBehavior.Enabled)
        {
            WriteCore(in logEntry, writingContext);
        }
    }

    protected virtual void WriteCore<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleTemplateWritingContext writingContext)
    {
        writingContext.WriteAnsiCodes(DviZeConsoleColor.colorResetCode);

        if (style.ForegroundColor.HasValue)
        {
            writingContext.WriteAnsiCodes(style.ForegroundColor.Value.foregroundCode);
        }

        if (style.BackgroundColor.HasValue)
        {
            writingContext.WriteAnsiCodes(style.BackgroundColor.Value.backgroundCode);
        }

        if (style.SwapForegroundAndBackgroundColors == true)
        {
            writingContext.WriteAnsiCodes("\e[7m");
        }

        if (style.Bold == true)
        {
            writingContext.WriteAnsiCodes("\e[1m");
        }

        if (style.Dim == true)
        {
            writingContext.WriteAnsiCodes("\e[2m");
        }

        if (style.Italic == true)
        {
            writingContext.WriteAnsiCodes("\e[3m");
        }

        var underlineCode = style.UnderlineStyle switch
        {
            DviZeConsoleUnderlineStyle.Single => "\e[4m",
            DviZeConsoleUnderlineStyle.Double => "\e[21m",
            DviZeConsoleUnderlineStyle.Curly => "\e[4:3m",
            DviZeConsoleUnderlineStyle.Dotted => "\e[4:4m",
            DviZeConsoleUnderlineStyle.Dashed => "\e[4:5m",
            _ => null,
        };

        if (underlineCode != null)
        {
            writingContext.WriteAnsiCodes(underlineCode);
        }

        if (style.UnderlineColor.HasValue)
        {
            writingContext.WriteAnsiCodes(style.UnderlineColor.Value.underlineColorCode);
        }

        if (style.Strikethrough == true)
        {
            writingContext.WriteAnsiCodes("\e[9m");
        }

        if (style.Overline == true)
        {
            writingContext.WriteAnsiCodes("\e[53m");
        }

        if (style.Blink == true)
        {
            writingContext.WriteAnsiCodes("\e[5m");
        }

        if (style.Hidden == true)
        {
            writingContext.WriteAnsiCodes("\e[8m");
        }
    }
}
