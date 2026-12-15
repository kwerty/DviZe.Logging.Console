using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Kwerty.DviZe.Logging.Console;

public sealed class DviZeConsoleBuilder<TTemplate> where TTemplate : IDviZeConsoleTemplate
{
    readonly OptionsBuilder<DviZeConsoleOptions> optionsBuilder;

    internal DviZeConsoleBuilder(OptionsBuilder<DviZeConsoleOptions> optionsBuilder)
    {
        this.optionsBuilder = optionsBuilder;
    }

    /// <summary>
    /// Parsing a category into its namespace and class name parts isn't free, so the result is cached by default.
    /// This can become a problem when loggers use dynamically generated categories (eg.. "User1", "User2", "User3"),
    /// since the set of distinct categories is effectively unbounded, causing each one to leak memory for the life
    /// of the process. In practice this is rarely an issue, since convention is to use the fully qualified class name
    /// as the category (dynamic categories are generally considered an anti-pattern), but if you're stuck with
    /// misbehaving loggers you should pass <see langword="true"/> to disable caching, at the cost of re-parsing the
    /// category every time.
    /// </summary>
    public DviZeConsoleBuilder<TTemplate> LoggerCategoriesAreUnbounded(bool loggerCategoriesAreUnbounded)
    {
        optionsBuilder.Configure(options => options.LoggerCategoriesAreUnbounded = loggerCategoriesAreUnbounded);
        return this;
    }

    public DviZeConsoleBuilder<TTemplate> UseTimestampFormat([StringSyntax(StringSyntaxAttribute.DateTimeFormat)] string timestampFormat)
    {
        ValidateTimestampFormat(timestampFormat, nameof(timestampFormat));
        optionsBuilder.Configure(options => options.TimestampFormat = timestampFormat);
        return this;
    }

    public DviZeConsoleBuilder<TTemplate> UseUtcTimestamp(bool useUtcTimestamp)
    {
        optionsBuilder.Configure(options => options.UseUtcTimestamp = useUtcTimestamp);
        return this;
    }

    public DviZeConsoleBuilder<TTemplate> IncludeScopes(bool includeScopes)
    {
        optionsBuilder.Configure(options => options.IncludeScopes = includeScopes);
        return this;
    }

    public DviZeConsoleBuilder<TTemplate> UseColorBehavior(LoggerColorBehavior colorBehavior)
    {
        optionsBuilder.Configure(options => options.ColorBehavior = colorBehavior);
        return this;
    }

    /// <summary>
    /// Works around the Windows conhost <see href="https://github.com/microsoft/terminal/issues/3088">exact wrap bug</see> by
    /// writing a space after any line that exactly fills the console's width, which prevents lines from incorrectly merging
    /// on a resize. It's on by default, though it isn't needed in Windows Terminal, the default terminal since Windows 11 22H2.
    /// </summary>
    public DviZeConsoleBuilder<TTemplate> UseExactWrapWorkaround(bool useExactWrapWorkaround)
    {
        optionsBuilder.Configure(options => options.UseExactWrapWorkaround = useExactWrapWorkaround);
        return this;
    }

    /// <summary>
    /// Works around the Windows conhost <see href="https://github.com/microsoft/terminal/issues/3088">exact wrap bug</see> by
    /// writing the text after any line that exactly fills the console's width, which prevents lines from incorrectly merging
    /// on a resize. It isn't needed in Windows Terminal, the default terminal since Windows 11 22H2.
    /// </summary>
    public DviZeConsoleBuilder<TTemplate> UseExactWrapWorkaround(string text)
    {
        ArgumentNullException.ThrowIfNull(text, nameof(text));

        optionsBuilder.Configure(options =>
        {
            options.UseExactWrapWorkaround = true;
            options.ExactWrapWorkaroundText = text;
        });

        return this;
    }

    public DviZeConsoleBuilder<TTemplate> ConfigureDefaultColors(IReadOnlyDictionary<LogLevel, DviZeConsoleColorPair> colorMap)
    {
        ArgumentNullException.ThrowIfNull(colorMap, nameof(colorMap));

        foreach (var (logLevel, colorPair) in colorMap)
        {
            ConfigureDefaultColors(logLevel, colorPair);
        }

        return this;
    }

    public DviZeConsoleBuilder<TTemplate> ConfigureDefaultColors(LogLevel logLevel, DviZeConsoleColorPair colorPair)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(logLevel, LogLevel.None, nameof(logLevel));
        optionsBuilder.Configure(options => options.DefaultColors[logLevel] = DviZeConsoleColorPair.Merge(options.DefaultColors[logLevel], colorPair));
        return this;
    }

    public DviZeConsoleBuilder<TTemplate> ConfigureDefaultForegroundColor(LogLevel logLevel, DviZeConsoleColor color)
        => ConfigureDefaultColors(logLevel, new DviZeConsoleColorPair(color, default));

    public DviZeConsoleBuilder<TTemplate> ConfigureDefaultBackgroundColor(LogLevel logLevel, DviZeConsoleColor color)
        => ConfigureDefaultColors(logLevel, new DviZeConsoleColorPair(default, color));

    public DviZeConsoleBuilder<TTemplate> AddComposer<TComposer>() where TComposer : DviZeConsoleComposer, IDviZeConsoleComposer<TTemplate>, new()
        => AddComposer(() => new TComposer());

    public DviZeConsoleBuilder<TTemplate> AddComposer<TComposer>(Func<TComposer> factory) where TComposer : DviZeConsoleComposer, IDviZeConsoleComposer<TTemplate>
    {
        ArgumentNullException.ThrowIfNull(factory, nameof(factory));

        optionsBuilder.Configure(options =>
        {
            var composer = factory();

            if (composer == null
                || composer.options != null)
            {
                throw new InvalidOperationException("The factory must return a new composer.");
            }

            composer.options = options;
            options.composers = [.. options.composers, composer];
        });

        return this;
    }

    static void ValidateTimestampFormat(string timestampFormat, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(timestampFormat, paramName);

        try
        {
            _ = DateTimeOffset.UtcNow.ToString(timestampFormat);
        }
        catch (FormatException)
        {
            throw new ArgumentOutOfRangeException(paramName);
        }
    }
}
