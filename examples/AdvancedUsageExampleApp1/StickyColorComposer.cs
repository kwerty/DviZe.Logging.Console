using Kwerty.DviZe.Logging.Console;
using Kwerty.DviZe.Logging.Console.Composers;
using Kwerty.DviZe.Logging.Console.Templates;
using System.Collections.Generic;
using System.Threading;

namespace AdvancedUsageExampleApp1;

/// <summary>
/// This composer gives every category its own color, cycling through six, so log entries can be correlated at a
/// glance. Targets IDefaultTemplate, so it works with any template that implements it.
/// </summary>
public class StickyColorComposer(FilteringCriteria filteringCriteria)
    : FilteredComposerBase<IDefaultTemplate>(filteringCriteria)
{
    static readonly DviZeConsoleColor[] colors =
    [
        DviZeConsoleColor.Parse("#6EBEFF"), // Sky blue.
        DviZeConsoleColor.Parse("#BE96FF"), // Lavender.
        DviZeConsoleColor.Parse("#5ADCD2"), // Teal.
        DviZeConsoleColor.Parse("#FF8CC8"), // Pink.
        DviZeConsoleColor.Parse("#BEE66E"), // Lime.
        DviZeConsoleColor.Parse("#F0C864"), // Yellow.
    ];

    readonly Lock lockObj = new();
    readonly Dictionary<string, DviZeConsoleColor> assigned = [];

    protected override void ComposeCore<TState>(in DviZeConsoleLogEntry<TState> logEntry, IDefaultTemplate template)
    {
        // When loggers use dynamically generated categories (eg.. "User1", "User2", "User3"), the set of distinct
        // categories is effectively unbounded, and remembering a color for each would leak memory for the life
        // of the process.
        if (options.LoggerCategoriesAreUnbounded)
        {
            return;
        }

        lock (lockObj)
        {
            if (!assigned.TryGetValue(logEntry.Category, out var color))
            {
                color = colors[assigned.Count % colors.Length];
                assigned.Add(logEntry.Category, color);
            }

            template.Style.ForegroundColor = color;
        }
    }
}
