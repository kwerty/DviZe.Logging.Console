using Kwerty.DviZe.Logging.Console;
using Kwerty.DviZe.Logging.Console.Composers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace AdvancedUsageExampleApp1;

/// <summary>
/// This composer tracks each endpoint's recent pings across log entries, for PingHistoryComponent to draw.
/// </summary>
public class PingHistoryComposer : FilteredLogStateComposerBase<CustomTemplate, EndpointPingLogState>
{
    readonly Lock lockObj = new();
    readonly Dictionary<Uri, List<PingResult>> recentResultsByUrl = [];

    protected override void ComposeCore<TState>(in DviZeConsoleLogEntry<TState> logEntry, EndpointPingLogState logState, CustomTemplate template)
    {
        PingResult result;
        if (logState is EndpointPingLogState.ResponseReceived responseReceived)
        {
            result = responseReceived.IsSlow ? PingResult.Slow : PingResult.Ok;
        }
        else if (logState is EndpointPingLogState.Failed)
        {
            result = PingResult.Failed;
        }
        else
        {
            return;
        }

        lock (lockObj)
        {
            if (!recentResultsByUrl.TryGetValue(logState.Url, out var recentResults))
            {
                recentResults = Enumerable.Repeat(PingResult.None, count: 12).ToList();
                recentResultsByUrl.Add(logState.Url, recentResults);
            }

            recentResults.RemoveAt(0);
            recentResults.Add(result);

            template.PingHistory.RecentResults = recentResults;
        }
    }
}
