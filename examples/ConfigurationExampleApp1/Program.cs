using Kwerty.DviZe.Logging.Console;
using Kwerty.DviZe.Logging.Console.Templates;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace ConfigurationExampleApp1;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        // DviZeConsole derives from ConsoleFormatter, the same as .NET's built-in formatters (SimpleConsoleFormatter,
        // JsonConsoleFormatter and SystemdConsoleFormatter).

        // It can be configured in appsettings.json like any other formatter:
        // - Logging:Console:FormatterName selects the formatter.
        // - Logging:Console:FormatterOptions is the configuration shared by all formatters.

        // Just for DviZeConsole:
        // - Logging:Console:DviZeConsole is shared by all consoles.
        // - Logging:Console:DviZeConsole:{name} for a named console.

        // The included appsettings.json is not representative of a real config!
        // It puts settings in multiple sections for demonstration purposes only.
        // A typical app using only the default DviZeConsole would just put everything in Logging:Console:DviZeConsole.

        // While the app runs, edit appsettings.json to see changes reflected in real time.
        // Note, the app prints the path of the appsettings.json it reads, typically in the build output folder.

        builder.Logging
            .ClearProviders() // Stops logging to the Windows Event Log.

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
