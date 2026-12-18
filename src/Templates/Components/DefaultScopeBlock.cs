using System.Collections.Generic;

namespace Kwerty.DviZe.Logging.Console.Templates.Components;

public sealed class DefaultScopeBlock : DviZeConsoleTemplate, IScopeComponent
{
    readonly List<string> items = [];

    public void AddItem(string item)
    {
        items.Add(item);
    }

    public override void Reset(DviZeConsoleOptions options)
    {
        base.Reset(options);
        items.Clear();
    }

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        foreach (var item in items)
        {
            WriteItem(item, writer);
        }

        if (options.IncludeScopes)
        {
            logEntry.ForEachScope(WriteItem, writer);
        }
    }

    static void WriteItem(object item, DviZeConsoleWriter writer)
    {
        writer.Write("└─ ");
        writer.WriteLine(item?.ToString() ?? "(null)"); // Microsoft's logging tolerates null scopes.
    }
}
