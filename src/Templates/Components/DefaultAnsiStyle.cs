namespace Kwerty.DviZe.Logging.Console.Templates.Components;

/// <summary>
/// A component that sets an ANSI style by log level, from <see cref="DviZeConsoleOptions.DefaultStyles"/>.
/// </summary>
public sealed class DefaultAnsiStyle(DviZeConsoleStyle initial = default) : AnsiStyle(initial)
{
    public override DviZeConsoleStyle GetEffectiveStyle<TState>(in DviZeConsoleLogEntry<TState> logEntry)
        => DviZeConsoleStyle.Composite(options.DefaultStyles[logEntry.LogLevel], style);
}
