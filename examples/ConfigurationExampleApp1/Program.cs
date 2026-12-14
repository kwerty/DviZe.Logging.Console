using Kwerty.DviZe.Logging.Console;
using Kwerty.DviZe.Logging.Console.Templates;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationExampleApp1;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        var builder = Host.CreateApplicationBuilder(args);

        // The included appsettings.json is for example purposes only, and isn't representative of what you'd
        // normally do. It spreads its settings across multiple sections to show the order they're read in. A real
        // app with one console would usually just set everything in Logging:Console:DviZeConsole.

        // Configuration is pulled from Logging:Console:FormatterOptions, Logging:Console:DviZeConsole
        // and Logging:Console:DviZeConsole:{name}, in that order, overwriting as it goes.

        // Logging:Console:FormatterName picks the console that writes (Compact or Detailed).
        // It also lets you pick Microsoft's built-in Simple or Json, which read only FormatterOptions.

        // While the app runs, edit appsettings.json to see changes reflected in real time.
        // Note, the app prints the path of the appsettings.json it reads, typically in the build output folder.

        builder.Logging

            // A console named Compact, which Logging:Console:FormatterName in appsettings.json picks to start with.
            .AddDviZeConsole<DefaultTemplate>("Compact", consoleBuilder =>
            {
                consoleBuilder
                    .StripNamespace("ConfigurationExampleApp1")

                    // Code overwrites configuration, so this takes precedence over UseUtcTimestamp in appsettings.json.
                    .UseUtcTimestamp(false);
            })

            // And one named Detailed, which writes more detail.
            // Set Logging:Console:FormatterName to Detailed to switch to it.
            .AddDviZeConsole<DefaultTemplate>("Detailed");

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
