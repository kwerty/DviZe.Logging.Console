using Kwerty.DviZe.Logging.Console;

namespace AdvancedUsageExampleApp1;

/// <summary>
/// This component shows a response's time as signal bars.
/// </summary>
public class LatencyMeterComponent : DviZeConsoleTemplate
{
    public bool HasValue<TState>(in DviZeConsoleLogEntry<TState> logEntry)
    {
        return logEntry.TryGetState<EndpointPingLogState.ResponseReceived>(out _);
    }

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        if (logEntry.TryGetState<EndpointPingLogState.ResponseReceived>(out var responseReceived))
        {
            var litBars = responseReceived.ResponseTimeMs switch
            {
                < 500 => 4,
                < 1000 => 3,
                < 3000 => 2,
                _ => 1,
            };

            for (var i = 0; i < 4; i++)
            {
                if (i == litBars)
                {
                    writer.SetStyle(new DviZeConsoleStyle { Dim = true }, compound: true); // Dims the remaining unlit bars.
                }

                writer.Write("▂▄▆█"[i]);
            }
        }
    }
}
