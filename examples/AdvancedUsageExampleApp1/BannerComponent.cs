using Kwerty.DviZe.Color;
using Kwerty.DviZe.Logging.Console;

namespace AdvancedUsageExampleApp1;

/// <summary>
/// This component draws the app's banner in place of the entry, when monitoring starts.
/// </summary>
public class BannerComponent : DviZeConsoleTemplate
{
    public bool HasValue<TState>(in DviZeConsoleLogEntry<TState> logEntry)
    {
        return logEntry.TryGetState<AppLogState.Started>(out _);
    }

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        if (logEntry.TryGetState<AppLogState.Started>(out var started))
        {
            writer.WriteLine();

            string[] logo =
            [
                "█   █ █  █ ▄▀▀▄ ▀█▀ █ ▄▀▀▀   █  █ █▀▀▄ ▀█▀ █ █▄ ▄█ █▀▀▀ ▄▀▀▄",
                "█ █ █ █▀▀█ █▀▀█  █     ▀▀▄   █  █ █▄▄▀  █  █ █ ▀ █ █▀▀    ▀ ",
                " ▀ ▀  ▀  ▀ ▀  ▀  ▀    ▀▀▀     ▀▀  ▀     ▀  ▀ ▀   ▀ ▀▀▀▀   ▀ ",
            ];

            var gradient = DviZeColor.Gradient(
            [
                (DviZeColor.FromHex("#6EBEFF"), 0), // Sky blue.
                (DviZeColor.FromHex("#BE96FF"), 0.5), // Lavender.
                (DviZeColor.FromHex("#FF8CC8"), 1.0), // Pink.
            ], logo[0].Length);

            foreach (var row in logo)
            {
                writer.ResetStyle();
                writer.Write("  ");

                for (var i = 0; i < row.Length; i++)
                {
                    writer.SetStyle(new DviZeConsoleStyle { ForegroundColor = DviZeConsoleColor.FromRgb(gradient[i].R, gradient[i].G, gradient[i].B) });
                    writer.Write(row[i]);
                }

                writer.WriteLine();
            }

            writer.WriteLine();
            writer.SetStyle(new DviZeConsoleStyle { ForegroundColor = DviZeConsoleColor.Parse("#D2C3FF"), BackgroundColor = DviZeConsoleColor.Parse("#251E4A"), ExtendBackgroundColorToEndOfLine = true }); // Light lavender, on indigo.
            writer.Write(" 💜  What's Uptime? · Watching ");
            writer.Write(started.EndpointCount);
            writer.WriteLine(" endpoints · Ctrl+C to close");
        }
    }
}
