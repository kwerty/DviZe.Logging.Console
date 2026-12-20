namespace Kwerty.DviZe.Logging.Console.Composers;

/// <summary>
/// Base class for a composer that handles only one kind of log state.
/// </summary>
public abstract class FilteredLogStateComposerBase<TTemplate, TLogState>
    : DviZeConsoleComposer, IDviZeConsoleComposer<TTemplate> where TTemplate : IDviZeConsoleTemplate
{
    public void Compose<TState>(in DviZeConsoleLogEntry<TState> logEntry, TTemplate template)
    {
        if (logEntry.TryGetState<TLogState>(out var logState))
        {
            ComposeCore(in logEntry, logState, template);
        }
    }

    protected abstract void ComposeCore<TState>(in DviZeConsoleLogEntry<TState> logEntry, TLogState logState, TTemplate template);
}
