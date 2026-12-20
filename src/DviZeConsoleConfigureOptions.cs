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
            options.BaseStyle = DviZeConsoleStyle.Composite(options.BaseStyle, ParseStyle(section.GetSection(nameof(options.BaseStyle))));

            foreach (var styleSection in section.GetSection(nameof(options.DefaultStyles)).GetChildren())
            {
                var logLevel = Enum.Parse<LogLevel>(styleSection.Key, ignoreCase: true);
                options.DefaultStyles[logLevel] = DviZeConsoleStyle.Composite(options.DefaultStyles[logLevel], ParseStyle(styleSection));
            }
        }

        static DviZeConsoleStyle ParseStyle(IConfigurationSection section)
        {
            return new DviZeConsoleStyle
            {
                ForegroundColor = ParseColor(section[nameof(DviZeConsoleStyle.ForegroundColor)]),
                BackgroundColor = ParseColor(section[nameof(DviZeConsoleStyle.BackgroundColor)]),
                ExtendBackgroundColorToEndOfLine = ParseBool(section[nameof(DviZeConsoleStyle.ExtendBackgroundColorToEndOfLine)]),
                SwapForegroundAndBackgroundColors = ParseBool(section[nameof(DviZeConsoleStyle.SwapForegroundAndBackgroundColors)]),
                BoldOrIntense = ParseBool(section[nameof(DviZeConsoleStyle.BoldOrIntense)]),
                Dim = ParseBool(section[nameof(DviZeConsoleStyle.Dim)]),
                Italic = ParseBool(section[nameof(DviZeConsoleStyle.Italic)]),
                UnderlineStyle = ParseUnderlineStyle(section[nameof(DviZeConsoleStyle.UnderlineStyle)]),
                UnderlineColor = ParseColor(section[nameof(DviZeConsoleStyle.UnderlineColor)]),
                Strikethrough = ParseBool(section[nameof(DviZeConsoleStyle.Strikethrough)]),
                Overline = ParseBool(section[nameof(DviZeConsoleStyle.Overline)]),
                Blink = ParseBool(section[nameof(DviZeConsoleStyle.Blink)]),
                Hidden = ParseBool(section[nameof(DviZeConsoleStyle.Hidden)]),
            };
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
