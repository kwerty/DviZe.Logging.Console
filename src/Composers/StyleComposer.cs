using Kwerty.DviZe.Logging.Console.Templates;
using System;

namespace Kwerty.DviZe.Logging.Console.Composers;

public sealed class StyleComposer<TTemplate>
    : FilteredComposerBase<TTemplate> where TTemplate : IDefaultTemplate
{
    readonly DviZeConsoleStyle style;

    public StyleComposer(DviZeConsoleStyle style, FilteringCriteria filteringCriteria)
        : base(filteringCriteria)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(style, default, nameof(style));
        this.style = style;
    }

    protected override void ComposeCore<TState>(in DviZeConsoleLogEntry<TState> logEntry, TTemplate template)
    {
        if (style.ForegroundColor.HasValue)
        {
            template.Style.ForegroundColor = style.ForegroundColor.Value;
        }

        if (style.BackgroundColor.HasValue)
        {
            template.Style.BackgroundColor = style.BackgroundColor.Value;
        }

        if (style.ExtendBackgroundColorToEndOfLine.HasValue)
        {
            template.Style.ExtendBackgroundColorToEndOfLine = style.ExtendBackgroundColorToEndOfLine.Value;
        }

        if (style.SwapForegroundAndBackgroundColors.HasValue)
        {
            template.Style.SwapForegroundAndBackgroundColors = style.SwapForegroundAndBackgroundColors.Value;
        }

        if (style.BoldOrIntense.HasValue)
        {
            template.Style.BoldOrIntense = style.BoldOrIntense.Value;
        }

        if (style.Dim.HasValue)
        {
            template.Style.Dim = style.Dim.Value;
        }

        if (style.Italic.HasValue)
        {
            template.Style.Italic = style.Italic.Value;
        }

        if (style.UnderlineStyle.HasValue)
        {
            template.Style.UnderlineStyle = style.UnderlineStyle.Value;
        }

        if (style.UnderlineColor.HasValue)
        {
            template.Style.UnderlineColor = style.UnderlineColor.Value;
        }

        if (style.Strikethrough.HasValue)
        {
            template.Style.Strikethrough = style.Strikethrough.Value;
        }

        if (style.Overline.HasValue)
        {
            template.Style.Overline = style.Overline.Value;
        }

        if (style.Blink.HasValue)
        {
            template.Style.Blink = style.Blink.Value;
        }

        if (style.Hidden.HasValue)
        {
            template.Style.Hidden = style.Hidden.Value;
        }
    }
}
