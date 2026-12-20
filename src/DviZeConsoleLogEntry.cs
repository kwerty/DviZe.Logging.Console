using Microsoft.Extensions.Logging;
using System;

namespace Kwerty.DviZe.Logging.Console;

public readonly ref struct DviZeConsoleLogEntry<TState>
{
    readonly IExternalScopeProvider scopeProvider;
    readonly DviZeConsoleNamespaceResolver namespaceResolver;

    internal DviZeConsoleLogEntry(IExternalScopeProvider scopeProvider, DviZeConsoleNamespaceResolver namespaceResolver)
    {
        this.scopeProvider = scopeProvider;
        this.namespaceResolver = namespaceResolver;
    }

    public bool WasBuffered { get; init; }

    public required DateTimeOffset Timestamp { get; init; }

    public required LogLevel LogLevel { get; init; }

    public required string Category { get; init; }

    public required EventId EventId { get; init; }

    public required TState State { get; init; }

    public Exception Exception { get; init; }

    public string BufferedExceptionString { get; init; }

    public Func<TState, Exception, string> MessageFormatter { get; init; }

    public string BufferedMessage { get; init; }

    public void ForEachScope<TScopeState>(Action<object, TScopeState> callback, TScopeState state)
        => scopeProvider?.ForEachScope(callback, state);

    /// <summary>
    /// Gets the entry's state if it's a <typeparamref name="TLogState"/>.
    /// </summary>
    public bool TryGetState<TLogState>(out TLogState state)
    {
        // Avoids unnecessary boxing.
        if (typeof(TState).IsValueType
            && default(TState) != null
            && !typeof(TLogState).IsAssignableFrom(typeof(TState)))
        {
            state = default;
            return false;
        }

        if (State is TLogState t)
        {
            state = t;
            return true;
        }

        state = default;
        return false;
    }

    public string Namespace => namespaceResolver.Resolve(Category).Namespace;

    public string ClassName => namespaceResolver.Resolve(Category).ClassName;
}
