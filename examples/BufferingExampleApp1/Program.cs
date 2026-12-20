using Kwerty.DviZe.Logging.Console;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace BufferingExampleApp1;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Logging
            .SetMinimumLevel(LogLevel.Debug)
            .ClearProviders() // Stops logging to the Windows Event Log.
            .AddDviZeConsole(consoleBuilder =>
            {
                consoleBuilder
                    .StripNamespace("BufferingExampleApp1", matchNamespaceExactly: false)
                    .UseStyleForNamespace("Microsoft", new DviZeConsoleStyle { ForegroundColor = DviZeConsoleColor.Cyan })
                    .ConfigureBaseStyle(new DviZeConsoleStyle { ExtendBackgroundColorToEndOfLine = true })
                    .ConfigureDefaultStyles(new Dictionary<LogLevel, DviZeConsoleStyle>()
                    {
                        [LogLevel.Trace] = new() { ForegroundColor = DviZeConsoleColor.White },
                        [LogLevel.Debug] = new() { ForegroundColor = DviZeConsoleColor.White },
                        [LogLevel.Information] = new() { ForegroundColor = DviZeConsoleColor.White },
                        [LogLevel.Warning] = new() { ForegroundColor = DviZeConsoleColor.Black, BackgroundColor = DviZeConsoleColor.DarkYellow },
                        [LogLevel.Error] = new() { ForegroundColor = DviZeConsoleColor.White, BackgroundColor = DviZeConsoleColor.DarkRed },
                        [LogLevel.Critical] = new() { ForegroundColor = DviZeConsoleColor.White, BackgroundColor = DviZeConsoleColor.DarkRed },
                    });
            })
            // Buffer all log entries.
            // Note, this is a feature of Microsoft.Extensions.Telemetry, not DviZe.Logging.Console.
            .AddGlobalBuffer(LogLevel.Critical);

        builder.Services.AddHostedService<ExampleBackgroundService>();

        var host = builder.Build();

        // Restores legacy CTRL_CLOSE_EVENT handling on Windows, which was removed with .NET 10.
        // Without it, closing the console kills the process immediately, bypassing graceful shutdown.
        // https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/10.0/sigterm-signal-handler
        using var closeHandler = PosixSignalRegistration.Create(PosixSignal.SIGHUP, _ =>
        {
            var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();
            lifetime.StopApplication();
            lifetime.ApplicationStopped.WaitHandle.WaitOne();
        });

        await host.RunAsync();
    }
}
