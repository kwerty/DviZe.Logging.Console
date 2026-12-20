namespace Kwerty.DviZe.Logging.Console.Templates.Components;

public sealed class DefaultAnsiStyle(DviZeConsoleStyle initial = default) : AnsiStyle(initial)
{
    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        var style = DviZeConsoleStyle.Composite(options.DefaultStyles[logEntry.LogLevel], this.style);
        writer.SetStyle(in style);
    }
}
