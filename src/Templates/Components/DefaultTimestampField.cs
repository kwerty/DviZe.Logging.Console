using System;

namespace Kwerty.DviZe.Logging.Console.Templates.Components;

public sealed class DefaultTimestampField : ValueComponentBase<DateTimeOffset?>, ITimestampComponent
{
    DateTimeOffset? ITimestampComponent.Value
    {
        set => SetValue(value);
    }

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        var timestamp = GetEffectiveValue(in logEntry);
        if (timestamp.HasValue)
        {
            writer.Write(timestamp.Value, options.TimestampFormat);
        }
    }

    protected override DateTimeOffset? GetDefaultValue<TState>(in DviZeConsoleLogEntry<TState> logEntry)
        => logEntry.Timestamp;
}
