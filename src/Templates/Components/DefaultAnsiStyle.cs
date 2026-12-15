namespace Kwerty.DviZe.Logging.Console.Templates.Components;

public sealed class DefaultAnsiStyle : AnsiStyle
{
    protected override void WriteCore<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleTemplateWritingContext writingContext)
    {
        style = DviZeConsoleStyle.Merge(options.DefaultStyles[logEntry.LogLevel], style);
        base.WriteCore(in logEntry, writingContext);
    }
}
