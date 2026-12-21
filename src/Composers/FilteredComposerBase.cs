using System;

namespace Kwerty.DviZe.Logging.Console.Composers;

public abstract class FilteredComposerBase<TTemplate>
    : DviZeConsoleComposer, IDviZeConsoleComposer<TTemplate> where TTemplate : IDviZeConsoleTemplate
{
    protected readonly FilteringCriteria filteringCriteria;

    protected FilteredComposerBase(FilteringCriteria filteringCriteria)
    {
        ArgumentNullException.ThrowIfNull(filteringCriteria, nameof(filteringCriteria));
        this.filteringCriteria = filteringCriteria;
    }

    public void Compose<TState>(in DviZeConsoleLogEntry<TState> logEntry, TTemplate template)
    {
        if (filteringCriteria.Matches(in logEntry))
        {
            ComposeCore(in logEntry, template);
        }
    }

    protected abstract void ComposeCore<TState>(in DviZeConsoleLogEntry<TState> logEntry, TTemplate template);
}
