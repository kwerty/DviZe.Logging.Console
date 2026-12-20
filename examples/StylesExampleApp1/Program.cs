using Kwerty.DviZe.Logging.Console;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace StylesExampleApp1;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Logging
            .AddFilter("Microsoft", LogLevel.None)
            .ClearProviders() // Stops logging to the Windows Event Log.
            .AddDviZeConsole(consoleBuilder =>
            {
                // Style support varies by terminal. The classic Windows conhost has limited style support, while
                // Windows Terminal supports every style. Where a style isn't supported, the terminal shows the
                // text without it.

                consoleBuilder
                    .StripNamespace("StylesExampleApp1")
                    .UseStyleForEventId(DemoEventIds.Rgb, new DviZeConsoleStyle { ForegroundColor = DviZeConsoleColor.FromRgb(255, 128, 0) })
                    .UseStyleForEventId(DemoEventIds.Palette, new DviZeConsoleStyle { ForegroundColor = DviZeConsoleColor.FromIndex(39) })
                    .UseStyleForEventId(DemoEventIds.Background, new DviZeConsoleStyle { ForegroundColor = DviZeConsoleColor.Black, BackgroundColor = DviZeConsoleColor.Green })
                    .UseStyleForEventId(DemoEventIds.ExtendedBackground, new DviZeConsoleStyle { ForegroundColor = DviZeConsoleColor.Black, BackgroundColor = DviZeConsoleColor.Green, ExtendBackgroundColorToEndOfLine = true })
                    .UseStyleForEventId(DemoEventIds.Swapped, new DviZeConsoleStyle { ForegroundColor = DviZeConsoleColor.Cyan, SwapForegroundAndBackgroundColors = true })
                    .UseStyleForEventId(DemoEventIds.BoldOrIntense, new DviZeConsoleStyle { ForegroundColor = DviZeConsoleColor.Default, BoldOrIntense = true })
                    .UseStyleForEventId(DemoEventIds.BoldOrIntenseColor, new DviZeConsoleStyle { ForegroundColor = DviZeConsoleColor.DarkMagenta, BoldOrIntense = true })
                    .UseStyleForEventId(DemoEventIds.Dim, new DviZeConsoleStyle { Dim = true })
                    .UseStyleForEventId(DemoEventIds.Italic, new DviZeConsoleStyle { Italic = true })
                    .UseStyleForEventId(DemoEventIds.Underline, new DviZeConsoleStyle { UnderlineStyle = DviZeConsoleUnderlineStyle.Single })
                    .UseStyleForEventId(DemoEventIds.DoubleUnderline, new DviZeConsoleStyle { UnderlineStyle = DviZeConsoleUnderlineStyle.Double })
                    .UseStyleForEventId(DemoEventIds.CurlyUnderline, new DviZeConsoleStyle { UnderlineStyle = DviZeConsoleUnderlineStyle.Curly, UnderlineColor = DviZeConsoleColor.Red })
                    .UseStyleForEventId(DemoEventIds.DottedUnderline, new DviZeConsoleStyle { UnderlineStyle = DviZeConsoleUnderlineStyle.Dotted })
                    .UseStyleForEventId(DemoEventIds.DashedUnderline, new DviZeConsoleStyle { UnderlineStyle = DviZeConsoleUnderlineStyle.Dashed, UnderlineColor = DviZeConsoleColor.FromRgb(0, 200, 255) })
                    .UseStyleForEventId(DemoEventIds.Strikethrough, new DviZeConsoleStyle { Strikethrough = true })
                    .UseStyleForEventId(DemoEventIds.Overline, new DviZeConsoleStyle { Overline = true })
                    .UseStyleForEventId(DemoEventIds.Blink, new DviZeConsoleStyle { Blink = true })
                    .UseStyleForEventId(DemoEventIds.Hidden, new DviZeConsoleStyle { Hidden = true })
                    .UseStyleForEventId(DemoEventIds.Combined, new DviZeConsoleStyle
                    {
                        ForegroundColor = DviZeConsoleColor.Yellow,
                        BackgroundColor = DviZeConsoleColor.FromIndex(54),
                        Italic = true,
                        UnderlineStyle = DviZeConsoleUnderlineStyle.Curly,
                        UnderlineColor = DviZeConsoleColor.FromRgb(0, 255, 128),
                        Overline = true,
                    });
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
