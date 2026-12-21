using Kwerty.DviZe.Logging.Console;

namespace AdvancedUsageExampleApp1;

/// <summary>
/// This component writes the endpoint's details.
/// </summary>
public class EndpointInfoComponent : DviZeConsoleTemplate
{
    public bool HasValue<TState>(in DviZeConsoleLogEntry<TState> logEntry)
    {
        return logEntry.TryGetState<EndpointLogState>(out _);
    }

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        if (logEntry.TryGetState<EndpointLogState>(out var endpointLogState))
        {
            writer.Write(endpointLogState.Url);

            if (logEntry.TryGetState<EndpointPingLogState>(out var endpointPingLogState))
            {
                writer.Write(" · Ping #");
                writer.Write(endpointPingLogState.PingAttempt);
                writer.Write(" · Request ");
                writer.Write(endpointPingLogState.RequestId);
            }
        }
    }
}
