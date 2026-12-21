using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AdvancedUsageExampleApp1;

public class ExampleBackgroundService(ILoggerFactory loggerFactory) : BackgroundService
{
    // The URLs are for display only; NetworkSimulator simulates the requests.
    static readonly (string Name, string Url, double FailureRate)[] endpoints =
    [
        ("Website", "https://www.example.com/", FailureRate: 0),
        ("API", "https://api.example.com/health", FailureRate: 0),
        ("Shop", "https://shop.example.net/", FailureRate: 0.1),
        ("Intranet", "https://intranet.example.com/", FailureRate: 0.7),
    ];

    readonly ILogger logger = loggerFactory.CreateLogger<ExampleBackgroundService>();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation(new AppLogState.Started(endpoints.Length),
            static (s, _) => $"Watching {s.EndpointCount} endpoints.");

        await using var runner = new Runner<EndpointMonitor>(loggerFactory);

        foreach (var (name, url, failureRate) in endpoints)
        {
            // Named after the endpoint, so the console shows its name and StickyColorComposer gives it a color.
            var endpointLogger = loggerFactory.CreateLogger(name);

            await runner.StartWorkerAsync(new EndpointMonitor(new Uri(url), failureRate, endpointLogger), stoppingToken);
        }

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
