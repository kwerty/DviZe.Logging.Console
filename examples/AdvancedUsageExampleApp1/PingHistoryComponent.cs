using Kwerty.DviZe.Logging.Console;
using System.Collections.Generic;

namespace AdvancedUsageExampleApp1;

/// <summary>
/// This component shows an endpoint's recent pings as bars.
/// </summary>
public class PingHistoryComponent : DviZeConsoleTemplate
{
    static readonly DviZeConsoleColor green = DviZeConsoleColor.Parse("#78DCA0");
    static readonly DviZeConsoleColor yellowGreen = DviZeConsoleColor.Parse("#B4D278");
    static readonly DviZeConsoleColor red = DviZeConsoleColor.Parse("#FF465A");
    static readonly DviZeConsoleColor charcoal = DviZeConsoleColor.Parse("#3C4250");
    readonly List<PingResult> recentResults = [];

    public IReadOnlyList<PingResult> RecentResults
    {
        set
        {
            recentResults.Clear();
            recentResults.AddRange(value);
        }
    }

    // Templates are reused across log entries to keep the hot path allocation free.
    public override void Reset(DviZeConsoleOptions options)
    {
        base.Reset(options);
        recentResults.Clear();
    }

    public bool HasValue<TState>(in DviZeConsoleLogEntry<TState> logEntry)
    {
        return recentResults.Count > 0;
    }

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        for (var i = 0; i < recentResults.Count; i++)
        {
            var style = recentResults[i] switch
            {
                PingResult.Ok => new DviZeConsoleStyle { ForegroundColor = green },
                PingResult.Slow => new DviZeConsoleStyle { ForegroundColor = yellowGreen },
                PingResult.Failed => new DviZeConsoleStyle { ForegroundColor = red },
                _ => new DviZeConsoleStyle { ForegroundColor = charcoal }, // Empty bar.
            };

            writer.SetStyle(in style);
            writer.Write('▮');
        }
    }
}
