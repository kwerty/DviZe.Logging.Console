using Kwerty.DviZe.Logging.Console;
using Kwerty.DviZe.Logging.Console.Composers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedUsageExampleApp1;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        var builder = Host.CreateApplicationBuilder(args);

        builder.Logging
            .SetMinimumLevel(LogLevel.Debug)
            .AddFilter("Microsoft", LogLevel.Warning)
            .ClearProviders() // Stops logging to the Windows Event Log.
            .AddDviZeConsole<CustomTemplate>(consoleBuilder =>
            {
                // Style support varies by terminal. The classic Windows conhost has limited style support, while
                // Windows Terminal supports every style. Where a style isn't supported, the terminal shows the
                // text without it.

                consoleBuilder
                    .ConfigureDefaultStyles(new Dictionary<LogLevel, DviZeConsoleStyle>()
                    {
                        [LogLevel.Debug] = new() { ForegroundColor = DviZeConsoleColor.Parse("#8A96AA") }, // Gray.
                        [LogLevel.Information] = new() { ForegroundColor = DviZeConsoleColor.Parse("#DCE1EB") }, // Off-white.
                        [LogLevel.Warning] = new() { ForegroundColor = DviZeConsoleColor.Parse("#FFBE5A"), UnderlineStyle = DviZeConsoleUnderlineStyle.Curly, UnderlineColor = DviZeConsoleColor.Parse("#FF6E50") }, // Orange, underlined in red.
                        [LogLevel.Error] = new() { ForegroundColor = DviZeConsoleColor.Parse("#FF465A"), SwapForegroundAndBackgroundColors = true, BoldOrIntense = true, Blink = true }, // A blinking red bar.
                    })
                    .AddComposer(() => new StickyColorComposer(FilteringCriteria.FilterByLogState<EndpointLogState>()))
                    .AddComposer<LatencyComposer>()
                    .AddComposer<PingHistoryComposer>();
            });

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
