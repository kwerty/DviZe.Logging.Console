using System;

namespace Kwerty.DviZe.Logging.Console.Templates.Components;

public sealed class DefaultExceptionBlock : ValueComponentBase<string>, IExceptionComponent
{
    string IExceptionComponent.Value
    {
        set => SetValue(value);
    }

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        var exceptionString = GetEffectiveValue(in logEntry);
        if (exceptionString != null)
        {
            foreach (var line in exceptionString.AsSpan().EnumerateLines())
            {
                writer.Write("│ ");
                writer.WriteLine(line);
            }
        }
    }

    protected override string GetDefaultValue<TState>(in DviZeConsoleLogEntry<TState> logEntry)
    {
        if (logEntry.WasBuffered)
        {
            return logEntry.BufferedExceptionString;
        }
        else
        {
            var exceptionString = logEntry.Exception?.ToString();
            return !string.IsNullOrEmpty(exceptionString) ? exceptionString : null;
        }
    }
}
