using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace AdvancedUsageExampleApp1;

/// <summary>
/// Simulates pinging one URL approx every five seconds, so the console has entries to show.
/// </summary>
public class EndpointMonitor(Uri url, double failureRate, ILogger logger) : Worker
{
    readonly Stopwatch pingStopwatch = new();
    readonly Stopwatch downtimeStopwatch = new();
    Task backgroundTask;
    int pingAttempt;
    int failuresInARow;

    protected override Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        backgroundTask = PingAsync(Context.StoppingToken);
        return Task.CompletedTask;
    }

    protected override Task OnStoppingAsync() => backgroundTask;

    async Task PingAsync(CancellationToken stoppingToken)
    {
        const int failuresUntilDown = 3;

        logger.LogDebug(new EndpointLogState(url), static (_, _) => "Pinging about every 5 seconds.");

        try
        {
            while (true)
            {
                var delayMs = failuresInARow >= failuresUntilDown
                    ? 15_000 // Down, so pinged less often.
                    : Random.Shared.Next(4000, 6000); // Add jitter.

                await Task.Delay(delayMs, stoppingToken);

                pingAttempt++;
                var requestId = Guid.NewGuid();

                try
                {
                    pingStopwatch.Restart();
                    await NetworkSimulator.SendAsync(failureRate, stoppingToken);
                    var responseTimeMs = (int)pingStopwatch.ElapsedMilliseconds;

                    var isSlow = responseTimeMs >= 1000;
                    var logState = new EndpointPingLogState.ResponseReceived(url, pingAttempt, requestId, responseTimeMs, isSlow);

                    logger.LogInformation(logState, static (s, _) => $"200 OK in {s.ResponseTimeMs}ms.");

                    if (failuresInARow >= failuresUntilDown)
                    {
                        logger.LogInformation(new EndpointLogState.Recovered(url, downtimeStopwatch.Elapsed),
                            static (s, _) => $"😇 Back after {s.Downtime.TotalSeconds:0} seconds down.");
                    }

                    failuresInARow = 0;
                }
                catch (SocketException ex)
                {
                    failuresInARow++;

                    logger.LogWarning(new EndpointPingLogState.Failed(url, pingAttempt, requestId), ex, static (_, _) => "Ping failed.");

                    if (failuresInARow == failuresUntilDown)
                    {
                        downtimeStopwatch.Restart();

                        logger.LogError(new EndpointLogState(url),
                            static (_, _) => $"👿 Down, after {failuresUntilDown} failed pings in a row. Pinging every 15 seconds until it's back.");
                    }
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }

        logger.LogInformation(new EndpointLogState(url), static (_, _) => "Stopped.");
    }
}
