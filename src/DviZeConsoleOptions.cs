using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Kwerty.DviZe.Logging.Console;

public sealed class DviZeConsoleOptions : IValidateOptions<DviZeConsoleOptions>
{
    internal DviZeConsoleComposer[] composers = []; // Untyped, but only contains composers matching the console's template.

    public bool LoggerCategoriesAreUnbounded { get; set; }

    public bool IncludeScopes { get; set; } = true;

    [StringSyntax(StringSyntaxAttribute.DateTimeFormat)]
    public string TimestampFormat { get; set; } = "HH:mm:ss";

    public bool UseUtcTimestamp { get; set; }

    public LoggerColorBehavior ColorBehavior { get; set; }

    public LoggerColorBehavior EffectiveColorBehavior
    {
        get
        {
            if (ColorBehavior == LoggerColorBehavior.Default)
            {
                return ConsoleUtils.EmitAnsiColorCodes ? LoggerColorBehavior.Enabled : LoggerColorBehavior.Disabled;
            }

            return ColorBehavior;
        }
    }

    public bool UseExactWrapWorkaround { get; set; } = true;

    public string ExactWrapWorkaroundText { get; set; } = " ";

    public IDictionary<LogLevel, DviZeConsoleStyle> DefaultStyles { get; } = new Dictionary<LogLevel, DviZeConsoleStyle>
    {
        [LogLevel.Trace] = new() { ForegroundColor = DviZeConsoleColor.Magenta },
        [LogLevel.Debug] = new() { ForegroundColor = DviZeConsoleColor.Magenta },
        [LogLevel.Information] = new() { ForegroundColor = DviZeConsoleColor.White },
        [LogLevel.Warning] = new() { ForegroundColor = DviZeConsoleColor.Yellow },
        [LogLevel.Error] = new() { ForegroundColor = DviZeConsoleColor.Red },
        [LogLevel.Critical] = new() { ForegroundColor = DviZeConsoleColor.Red },
    };

    ValidateOptionsResult IValidateOptions<DviZeConsoleOptions>.Validate(string name, DviZeConsoleOptions options)
    {
        var errors = new List<string>();

        if (options.DefaultStyles.Count != 6)
        {
            errors.Add($"{nameof(DviZeConsoleOptions)}.{nameof(DefaultStyles)} must contain entries for all six log levels.");
        }
        else
        {
            if (options.DefaultStyles.Keys.Any(logLevel => logLevel < LogLevel.Trace || logLevel >= LogLevel.None))
            {
                errors.Add($"{nameof(DviZeConsoleOptions)}.{nameof(DefaultStyles)} contains invalid entries.");
            }
        }

        if (string.IsNullOrWhiteSpace(options.TimestampFormat))
        {
            errors.Add($"{nameof(DviZeConsoleOptions)}.{nameof(TimestampFormat)} must not be empty.");
        }
        else
        {
            try
            {
                _ = DateTimeOffset.UtcNow.ToString(options.TimestampFormat);
            }
            catch (FormatException)
            {
                errors.Add($"{nameof(DviZeConsoleOptions)}.{nameof(TimestampFormat)} isn't a valid format.");
            }
        }

        return errors.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(errors);
    }
}
