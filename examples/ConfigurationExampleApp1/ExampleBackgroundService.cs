using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ConfigurationExampleApp1;

public class ExampleBackgroundService(ILogger<ExampleBackgroundService> logger, IHostEnvironment environment) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // The copy of appsettings.json the app reads, which depends on where it was started from.
        logger.LogInformation("Edit {path} while the app runs, eg.. set FormatterName to Detailed or Simple.",
            Path.Combine(environment.ContentRootPath, "appsettings.json"));

        // Logs every 5 seconds, so a change to appsettings.json shows while the app runs.
        while (true)
        {
            logger.LogWarning("This warning is colored by DefaultColors, unless ColorBehavior is Disabled.");

            using (logger.BeginScope("Example scope."))
            {
                logger.LogInformation("This line's scope shows when IncludeScopes is true.");
            }

            await Task.Delay(5000, stoppingToken);
        }
    }
}
