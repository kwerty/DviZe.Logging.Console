using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logging.Console.Templates.Components;

public sealed class DefaultEventIdField : ValueComponentBase<EventId?>, IEventIdComponent
{
    EventId? IEventIdComponent.Value
    {
        set => SetValue(value);
    }

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        var eventId = GetEffectiveValue(in logEntry);
        if (eventId.HasValue)
        {
            writer.Write(eventId.Value.Id);
        }
    }

    protected override EventId? GetDefaultValue<TState>(in DviZeConsoleLogEntry<TState> logEntry)
        => logEntry.EventId;
}
