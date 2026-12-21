using Kwerty.DviZe.Logging.Console;
using Kwerty.DviZe.Logging.Console.Composers;

namespace AdvancedUsageExampleApp1;

/// <summary>
/// This composer filters for log entries whose state is an EndpointPingLogState.ResponseReceived, and colors
/// the message green for a normal response, and yellow-green for a slow one.
/// </summary>
public class LatencyComposer : FilteredLogStateComposerBase<CustomTemplate, EndpointPingLogState.ResponseReceived>
{
    static readonly DviZeConsoleColor green = DviZeConsoleColor.Parse("#78DCA0");
    static readonly DviZeConsoleColor yellowGreen = DviZeConsoleColor.Parse("#B4D278");

    protected override void ComposeCore<TState>(in DviZeConsoleLogEntry<TState> logEntry,
        EndpointPingLogState.ResponseReceived logState, CustomTemplate template)
    {
        template.MessageStyle.ForegroundColor = logState.IsSlow ? yellowGreen : green;
    }
}
