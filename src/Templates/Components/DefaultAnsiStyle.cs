namespace Kwerty.DviZe.Logging.Console.Templates.Components;

public sealed class DefaultAnsiStyle : AnsiStyle
{
    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        var style = DviZeConsoleStyle.Merge(options.DefaultStyles[logEntry.LogLevel], this.style);
        writer.SetStyle(in style);
    }
}
