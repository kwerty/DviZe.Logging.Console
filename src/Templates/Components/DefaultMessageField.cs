namespace Kwerty.DviZe.Logging.Console.Templates.Components;

public sealed class DefaultMessageField : ValueComponentBase<string>, IMessageComponent
{
    string IMessageComponent.Value
    {
        set => SetValue(value);
    }

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        var message = GetEffectiveValue(in logEntry);
        if (message != null)
        {
            writer.Write(message);
        }
    }

    protected override string GetDefaultValue<TState>(in DviZeConsoleLogEntry<TState> logEntry)
    {
        if (logEntry.WasBuffered)
        {
            return logEntry.BufferedMessage;
        }
        else
        {
            var message = logEntry.MessageFormatter(logEntry.State, logEntry.Exception);
            return !string.IsNullOrEmpty(message) ? message : null;
        }
    }
}
