using Microsoft.Extensions.Logging;
using System;

namespace Kwerty.DviZe.Logging.Console;

public ref struct DviZeConsoleLogEntry<TState>
{
    readonly IExternalScopeProvider scopeProvider;
    readonly DviZeConsoleNamespaceResolver namespaceResolver;
    (string Namespace, string ClassName)? namespaceResult;

    internal DviZeConsoleLogEntry(IExternalScopeProvider scopeProvider, DviZeConsoleNamespaceResolver namespaceResolver)
    {
        this.scopeProvider = scopeProvider;
        this.namespaceResolver = namespaceResolver;
    }

    public readonly bool WasBuffered { get; init; }

    public required readonly DateTimeOffset Timestamp { get; init; }

    public required readonly LogLevel LogLevel { get; init; }

    public required readonly string Category { get; init; }

    public required readonly EventId EventId { get; init; }

    public required readonly TState State { get; init; }

    public readonly Exception Exception { get; init; }

    public readonly string BufferedExceptionString { get; init; }

    public readonly Func<TState, Exception, string> MessageFormatter { get; init; }

    public readonly string BufferedMessage { get; init; }

    public readonly void ForEachScope<TScopeState>(Action<object, TScopeState> callback, TScopeState state)
        => scopeProvider?.ForEachScope(callback, state);

    /// <summary>
    /// Gets the entry's state if it's a <typeparamref name="TLogState"/>.
    /// </summary>
    public readonly bool TryGetState<TLogState>(out TLogState state)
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

    public string Namespace => (namespaceResult ??= namespaceResolver.Resolve(Category)).Namespace;

    public string ClassName => (namespaceResult ??= namespaceResolver.Resolve(Category)).ClassName;
}
