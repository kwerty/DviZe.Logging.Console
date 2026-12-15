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
            options.UseExactWrapWorkaround = section.GetValue(nameof(options.UseExactWrapWorkaround), options.UseExactWrapWorkaround);
            options.ExactWrapWorkaroundText = section.GetValue(nameof(options.ExactWrapWorkaroundText), options.ExactWrapWorkaroundText);

            foreach (var colorSection in section.GetSection(nameof(options.DefaultColors)).GetChildren())
            {
                var logLevel = Enum.Parse<LogLevel>(colorSection.Key, ignoreCase: true);
                var colorPair = options.DefaultColors[logLevel];

                var foregroundColorName = colorSection[nameof(colorPair.ForegroundColor)];
                if (!string.IsNullOrEmpty(foregroundColorName))
                {
                    colorPair = colorPair with { ForegroundColor = DviZeConsoleColor.Parse(foregroundColorName) };
                }

                var backgroundColorName = colorSection[nameof(colorPair.BackgroundColor)];
                if (!string.IsNullOrEmpty(backgroundColorName))
                {
                    colorPair = colorPair with { BackgroundColor = DviZeConsoleColor.Parse(backgroundColorName) };
                }

                options.DefaultColors[logLevel] = colorPair;
            }
        }
    }
}
