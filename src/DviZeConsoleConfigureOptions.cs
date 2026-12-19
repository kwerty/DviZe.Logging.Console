using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Configuration;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using System;

namespace Kwerty.DviZe.Logging.Console;

internal sealed class DviZeConsoleConfigureOptions(ILoggerProviderConfiguration<ConsoleLoggerProvider> providerConfiguration)
    : IConfigureNamedOptions<DviZeConsoleOptions>
{
    public void Configure(DviZeConsoleOptions options) => Configure(Options.DefaultName, options);

    public void Configure(string name, DviZeConsoleOptions options)
    {
        var configuration = providerConfiguration.Configuration;

        // Configuration is loaded from three sections in order, overwriting as it goes:
        IConfigurationSection[] sections =
        [
            configuration.GetSection("FormatterOptions"), // 1. Logging:Console:FormatterOptions (where Microsoft's formatters read their settings).
            configuration.GetSection(nameof(DviZeConsole<>)), // 2. Logging:Console:DviZeConsole.
            configuration.GetSection(nameof(DviZeConsole<>)).GetSection(name), // 3. Logging:Console:DviZeConsole:Foo (named console).
        ];

        foreach (var section in sections)
        {
            options.IncludeScopes = section.GetValue(nameof(options.IncludeScopes), options.IncludeScopes);
            options.TimestampFormat = section.GetValue(nameof(options.TimestampFormat), options.TimestampFormat);
            options.UseUtcTimestamp = section.GetValue(nameof(options.UseUtcTimestamp), options.UseUtcTimestamp);
            options.ColorBehavior = section.GetValue(nameof(options.ColorBehavior), options.ColorBehavior);
            options.ExtendBackgroundColorToEndOfLine = section.GetValue(nameof(options.ExtendBackgroundColorToEndOfLine), options.ExtendBackgroundColorToEndOfLine);

            foreach (var styleSection in section.GetSection(nameof(options.DefaultStyles)).GetChildren())
            {
                var logLevel = Enum.Parse<LogLevel>(styleSection.Key, ignoreCase: true);

                var style = new DviZeConsoleStyle
                {
                    ForegroundColor = ParseColor(styleSection[nameof(DviZeConsoleStyle.ForegroundColor)]),
                    BackgroundColor = ParseColor(styleSection[nameof(DviZeConsoleStyle.BackgroundColor)]),
                    ExtendBackgroundColorToEndOfLine = ParseBool(styleSection[nameof(DviZeConsoleStyle.ExtendBackgroundColorToEndOfLine)]),
                    SwapForegroundAndBackgroundColors = ParseBool(styleSection[nameof(DviZeConsoleStyle.SwapForegroundAndBackgroundColors)]),
                    BoldOrIntense = ParseBool(styleSection[nameof(DviZeConsoleStyle.BoldOrIntense)]),
                    Dim = ParseBool(styleSection[nameof(DviZeConsoleStyle.Dim)]),
                    Italic = ParseBool(styleSection[nameof(DviZeConsoleStyle.Italic)]),
                    UnderlineStyle = ParseUnderlineStyle(styleSection[nameof(DviZeConsoleStyle.UnderlineStyle)]),
                    UnderlineColor = ParseColor(styleSection[nameof(DviZeConsoleStyle.UnderlineColor)]),
                    Strikethrough = ParseBool(styleSection[nameof(DviZeConsoleStyle.Strikethrough)]),
                    Overline = ParseBool(styleSection[nameof(DviZeConsoleStyle.Overline)]),
                    Blink = ParseBool(styleSection[nameof(DviZeConsoleStyle.Blink)]),
                    Hidden = ParseBool(styleSection[nameof(DviZeConsoleStyle.Hidden)]),
                };

                options.DefaultStyles[logLevel] = DviZeConsoleStyle.Merge(options.DefaultStyles[logLevel], style);
            }
        }
    }

    static DviZeConsoleColor? ParseColor(string value)
    {
        return !string.IsNullOrEmpty(value)
            ? DviZeConsoleColor.Parse(value)
            : null;
    }

    static bool? ParseBool(string value)
    {
        return !string.IsNullOrEmpty(value)
            ? bool.Parse(value)
            : null;
    }

    static DviZeConsoleUnderlineStyle? ParseUnderlineStyle(string value)
    {
        return !string.IsNullOrEmpty(value)
            ? Enum.Parse<DviZeConsoleUnderlineStyle>(value, ignoreCase: true)
            : null;
    }
}
