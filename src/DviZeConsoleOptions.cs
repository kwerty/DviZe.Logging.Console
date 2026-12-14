using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Kwerty.DviZe.Logging.Console;

public abstract class DviZeConsoleOptions
{
    private protected DviZeConsoleOptions()
    {
    }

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

    public IDictionary<LogLevel, DviZeConsoleColorPair> DefaultColors { get; } = new Dictionary<LogLevel, DviZeConsoleColorPair>
    {
        [LogLevel.Trace] = new(DviZeConsoleColor.Magenta, DviZeConsoleColor.Default),
        [LogLevel.Debug] = new(DviZeConsoleColor.Magenta, DviZeConsoleColor.Default),
        [LogLevel.Information] = new(DviZeConsoleColor.White, DviZeConsoleColor.Default),
        [LogLevel.Warning] = new(DviZeConsoleColor.Yellow, DviZeConsoleColor.Default),
        [LogLevel.Error] = new(DviZeConsoleColor.Red, DviZeConsoleColor.Default),
        [LogLevel.Critical] = new(DviZeConsoleColor.Red, DviZeConsoleColor.Default),
    };
}

public sealed class DviZeConsoleOptions<TTemplate>
    : DviZeConsoleOptions, IValidateOptions<DviZeConsoleOptions<TTemplate>> where TTemplate : IDviZeConsoleTemplate
{
    internal IDviZeConsoleComposer<TTemplate>[] composers = [];

    ValidateOptionsResult IValidateOptions<DviZeConsoleOptions<TTemplate>>.Validate(string name, DviZeConsoleOptions<TTemplate> options)
    {
        var errors = new List<string>();

        if (options.DefaultColors.Count != 6)
        {
            errors.Add($"{nameof(DviZeConsoleOptions)}.{nameof(DefaultColors)} must contain entries for all six log levels.");
        }
        else
        {
            if (options.DefaultColors.Keys.Any(logLevel => logLevel < LogLevel.Trace || logLevel >= LogLevel.None))
            {
                errors.Add($"{nameof(DviZeConsoleOptions)}.{nameof(DefaultColors)} contains invalid entries.");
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
